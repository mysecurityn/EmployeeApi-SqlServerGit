import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Employee, EmployeeInput } from './employee';

@Injectable({ providedIn: 'root' })
export class EmployeesService {
  private readonly http = inject(HttpClient);
  private readonly url = 'http://localhost:5050/api/employees';

  getAll() {
    return this.http.get<Employee[]>(this.url);
  }

  getById(id: number) {
    return this.http.get<Employee>(this.url + '/' + id);
  }

  create(body: EmployeeInput) {
    return this.http.post<Employee>(this.url, body);
  }

  update(id: number, body: EmployeeInput) {
    return this.http.put<void>(this.url + '/' + id, body);
  }

  delete(id: number) {
    return this.http.delete<void>(this.url + '/' + id);
  }
}
