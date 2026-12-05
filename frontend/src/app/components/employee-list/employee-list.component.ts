import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, debounceTime } from 'rxjs';
import { EmployeeService } from '../../services/employee.service';
import { Department, Employee } from '../../models/employee.model';
import { EmployeeFormComponent } from '../employee-form/employee-form.component';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, FormsModule, EmployeeFormComponent],
  templateUrl: './employee-list.component.html'
})
export class EmployeeListComponent implements OnInit {
  private api = inject(EmployeeService);

  employees = signal<Employee[]>([]);
  departments = signal<Department[]>([]);
  loading = signal(false);
  error = signal('');
  success = signal('');

  search = '';
  private search$ = new Subject<string>();

  showForm = signal(false);
  editing = signal<Employee | null>(null);

  ngOnInit(): void {
    this.load();
    this.api.getDepartments().subscribe({
      next: d => this.departments.set(d),
      error: e => this.error.set(e.message)
    });
    this.search$.pipe(debounceTime(300)).subscribe(() => this.load());
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.api.getAll(this.search).subscribe({
      next: list => { this.employees.set(list); this.loading.set(false); },
      error: e => { this.error.set(e.message); this.loading.set(false); }
    });
  }

  onSearch(): void { this.search$.next(this.search); }

  add(): void { this.editing.set(null); this.showForm.set(true); }

  edit(emp: Employee): void { this.editing.set(emp); this.showForm.set(true); }

  onSaved(msg: string): void {
    this.showForm.set(false);
    this.flash(msg);
    this.load();
  }

  remove(emp: Employee): void {
    if (!confirm(`Delete ${emp.firstName} ${emp.lastName}?`)) return;
    this.api.delete(emp.id).subscribe({
      next: () => { this.flash('Employee deleted.'); this.load(); },
      error: e => this.error.set(e.message)
    });
  }

  private flash(msg: string): void {
    this.success.set(msg);
    setTimeout(() => this.success.set(''), 3000);
  }
}
