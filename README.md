# EmployeeApi | SQL Server Database First

هذه النسخة تعتمد على جدول dbo.Employees في EmployeeDb. يطابق AppDbContext الجدول يدويًا. لا ينشئ التطبيق جداول أو يطبّق migrations ولا ينقل بيانات SQLite.

## 1. تجهيز SQL Server

افتح SSMS على خادم التطوير المطلوب باستخدام Windows Authentication. إذا كان الجدول موجودًا بالفعل وبنيته تطابق السكربت فيمكنك تجاوز خطوة الإنشاء. لتجهيز قاعدة جديدة أو إضافة البيانات التجريبية نفّذ EmployeeApi/Database/EmployeeDb.sql. ينشئ القاعدة والجدول والفهرس عند غيابها، ثم يضيف أرقام العينة غير الموجودة فقط. لا يعالج أرقامًا مكررة قديمة. إذا فشل إنشاء الفهرس راجع البيانات قبل التعديل. يحتاج تنفيذ السكربت إلى صلاحيات إنشاء العناصر المفقودة.

للتحقق من الخادم والجدول نفّذ في SSMS

```sql
SELECT @@SERVERNAME AS ServerName;
SELECT Id, FullName, Mobile FROM EmployeeDb.dbo.Employees ORDER BY Id;
```

## 2. ضبط الاتصال

الملف EmployeeApi/EmployeeApi.Api/appsettings.Development.json يفترض تشغيل API على Windows من Visual Studio بالاتصال المحلي الافتراضي localhost وحساب Windows الحالي. يحتاج الحساب صلاحيات SELECT وINSERT وUPDATE وDELETE على الجدول. عند اختلاف اسم الخادم عدّل Server فقط وفق اتصال SSMS. في JSON اكتب localhost\\SQLEXPRESS للنسخة المسماة، أو localhost,1433 إن كان الخادم يستمع فعلًا على ذلك المنفذ. عند تشغيل API داخل Docker Desktop على Windows يشير localhost للحاوية نفسها، وقد تحتاج إلى host.docker.internal وطريقة مصادقة تناسب الحاوية.

لـ SQL Authentication استخدم Manage User Secrets في مشروع EmployeeApi.Api لتعيين ConnectionStrings:EmployeeDb بسلسلة الاتصال الكاملة، أو عيّن متغير البيئة ConnectionStrings__EmployeeDb. لا تضع كلمة المرور في ملفات المشروع. الإعداد TrustServerCertificate=True مخصص لتطوير محلي. استخدم شهادة موثوقة مع التحقق منها في بيئة النشر.

## 3. التشغيل

افتح EmployeeApi/EmployeeApi.sln في Visual Studio وحدد EmployeeApi.Api مشروع بدء التشغيل. شغّل ملف تعريف EmployeeApi.Api بالضغط على F5. افتح http://localhost:5050/api/employees لتجربة القراءة. ظهور الأسماء العشرة متوقع عند تهيئة قاعدة فارغة بالسكربت.

بديل PowerShell من مجلد فك الضغط باستخدام .NET 10 SDK

```powershell
dotnet run --project EmployeeApi/EmployeeApi.Api
```

في نافذة أخرى من الجذر باستخدام Node.js 24

```powershell
cd ui
npm ci
npm start
```

افتح http://localhost:4200 . يدعم الاسم من 2 إلى 100 حرف والجوال من 8 إلى 15 رقمًا مع + اختيارية. يحافظ JSON على fullname للتوافق مع Angular. يربط EF Core الخاصية Fullname بالعمود FullName. التكرار يعتمد على القيمة النصية المخزنة في Mobile. الاستجابة 409 تعني تعارض رقم الجوال مع الفهرس الفريد.

## 4. اختبار اختياري على قاعدة تطوير

استخدم EmployeeApi/Employees.http. بعد الإضافة ضع رقم الموظف الجديد في @id قبل تنفيذ التعديل والحذف. أو شغّل python EmployeeApi/smoke.py من الجذر مع تشغيل الخادم. يضيف الاختبار موظفًا مؤقتًا ويجرب التكرار والتعديل والحذف.
