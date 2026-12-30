import { Component, computed, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { Employee } from './employee';
import { EmployeesService } from './employees.service';

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  templateUrl: './app.html'
})
export class App {
  private readonly api = inject(EmployeesService);
  readonly employees = signal<Employee[]>([]);
  readonly editing = signal<number | null>(null);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly message = signal('');
  readonly search = signal('');
  readonly filtered = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.employees().filter(e =>
      e.fullname.toLowerCase().includes(q) || e.mobile.includes(q));
  });

  readonly form = inject(FormBuilder).nonNullable.group({
    fullname: ['', [Validators.required, (control: AbstractControl<string>) => {
      const length = control.value.trim().length;
      return length >= 2 && length <= 100 ? null : { length: true };
    }]],
    mobile: ['', [Validators.required, Validators.pattern(/^\+?[0-9]{8,15}$/)]]
  });

  constructor() {
    this.load();
  }

  load() {
    this.request(this.api.getAll(), rows => this.employees.set(rows));
  }

  edit(id: number) {
    this.request(this.api.getById(id), employee => {
      this.editing.set(employee.id);
      this.form.reset({ fullname: employee.fullname, mobile: employee.mobile });
      document.getElementById('fullname')?.focus();
    });
  }

  cancel() {
    this.editing.set(null);
    this.form.reset();
    this.error.set('');
    this.message.set('');
  }

  save() {
    if (this.busy()) return;
    const values = this.form.getRawValue();
    const body = { fullname: values.fullname.trim(), mobile: values.mobile.trim() };
    this.form.setValue(body);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.message.set('');
      this.error.set('');
      return;
    }

    const id = this.editing();
    if (id === null) {
      this.request(this.api.create(body), created => {
        this.employees.update(rows => [...rows, created]);
        this.saved('تمت إضافة الموظف');
      });
    } else {
      this.request(this.api.update(id, body), () => {
        this.employees.update(rows => rows.map(e => e.id === id ? { id, ...body } : e));
        this.saved('تم حفظ التعديلات');
      });
    }
  }

  remove(employee: Employee) {
    if (!confirm('هل تريد حذف الموظف «' + employee.fullname + '»؟')) return;
    this.request(this.api.delete(employee.id), () => {
      this.employees.update(rows => rows.filter(e => e.id !== employee.id));
      if (this.editing() === employee.id) this.cancel();
      this.message.set('تم حذف الموظف');
    });
  }

  private saved(message: string) {
    this.cancel();
    this.search.set('');
    this.message.set(message);
  }

  private request<T>(source: Observable<T>, success: (value: T) => void) {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.message.set('');
    source.subscribe({
      next: result => {
        this.busy.set(false);
        success(result);
      },
      error: (err: HttpErrorResponse) => {
        this.busy.set(false);
        const details = Object.values(err.error?.errors ?? {}).flat().join(' ');
        if (err.status === 404) {
          this.error.set('الموظف غير موجود. ألغِ التعديل وحدّث القائمة.');
        } else if (err.status === 0) {
          this.error.set('تعذّر الاتصال بالخادم. تحقق من تشغيل API على المنفذ 5050 ثم حدّث القائمة.');
        } else {
          this.error.set(details || 'تعذّر تنفيذ الطلب. حاول مرة أخرى.');
        }
      }
    });
  }
}
