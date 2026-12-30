export interface EmployeeInput {
  fullname: string;
  mobile: string;
}

export interface Employee extends EmployeeInput {
  id: number;
}
