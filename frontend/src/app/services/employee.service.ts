import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Department, Employee, EmployeeUpsert } from '../models/employee.model';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/employees`;

  getAll(search = ''): Observable<Employee[]> {
    const params = search ? new HttpParams().set('search', search) : undefined;
    return this.http.get<Employee[]>(this.base, { params });
  }

  create(data: EmployeeUpsert): Observable<Employee> {
    return this.http.post<Employee>(this.base, data);
  }

  update(id: number, data: EmployeeUpsert): Observable<Employee> {
    return this.http.put<Employee>(`${this.base}/${id}`, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(`${environment.apiUrl}/departments`);
  }
}
