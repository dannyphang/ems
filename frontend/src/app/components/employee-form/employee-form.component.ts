import { Component, EventEmitter, Input, OnChanges, Output, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { EmployeeService } from '../../services/employee.service';
import { Department, Employee, EmployeeUpsert } from '../../models/employee.model';

/** Hire date must not be in the future. */
function notFutureDate(c: AbstractControl): ValidationErrors | null {
  if (!c.value) return null;
  const today = new Date(); today.setHours(0, 0, 0, 0);
  return new Date(c.value) > today ? { futureDate: true } : null;
}

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './employee-form.component.html'
})
export class EmployeeFormComponent implements OnChanges {
  @Input() employee: Employee | null = null;
  @Input() departments: Department[] = [];
  @Output() saved = new EventEmitter<string>();
  @Output() cancelled = new EventEmitter<void>();

  private fb = inject(FormBuilder);
  private api = inject(EmployeeService);

  saving = signal(false);
  serverError = signal('');

  form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.maxLength(50)]],
    lastName: ['', [Validators.required, Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    phone: ['', [Validators.pattern(/^\+?[0-9\- ]{8,15}$/)]],
    position: ['', [Validators.required, Validators.maxLength(100)]],
    salary: [0, [Validators.required, Validators.min(0), Validators.max(10_000_000)]],
    hireDate: ['', [Validators.required, notFutureDate]],
    departmentId: [0, [Validators.required, Validators.min(1)]],
    isActive: [true]
  });

  get isEdit(): boolean { return !!this.employee; }

  ngOnChanges(): void {
    this.serverError.set('');
    if (this.employee) {
      const { id, departmentName, ...rest } = this.employee;
      this.form.reset({ ...rest, phone: rest.phone ?? '' });
    } else {
      this.form.reset();
    }
  }

  /** True when a field should show its error message. */
  invalid(name: string): boolean {
    const c = this.form.get(name);
    return !!c && c.invalid && (c.touched || c.dirty);
  }

  hasError(name: string, error: string): boolean {
    return !!this.form.get(name)?.hasError(error);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.serverError.set('');
    const data = this.form.getRawValue() as EmployeeUpsert;
    data.departmentId = Number(data.departmentId);

    const req$ = this.isEdit
      ? this.api.update(this.employee!.id, data)
      : this.api.create(data);

    req$.subscribe({
      next: () => {
        this.saving.set(false);
        this.saved.emit(this.isEdit ? 'Employee updated.' : 'Employee added.');
      },
      error: e => { this.saving.set(false); this.serverError.set(e.message); }
    });
  }
}
