export interface Employee {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string | null;
  position: string;
  salary: number;
  hireDate: string;        // yyyy-MM-dd
  isActive: boolean;
  departmentId: number;
  departmentName: string;
}

export type EmployeeUpsert = Omit<Employee, 'id' | 'departmentName'>;

export interface Department {
  id: number;
  name: string;
}
