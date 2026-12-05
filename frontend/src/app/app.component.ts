import { Component } from '@angular/core';
import { EmployeeListComponent } from './components/employee-list/employee-list.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [EmployeeListComponent],
  template: `
    <header class="topbar">
      <h1>Employee Management System</h1>
    </header>
    <main class="container">
      <app-employee-list />
    </main>
  `
})
export class AppComponent {}
