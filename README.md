# 💰 Loan Management System – Full Stack (ASP.NET 8 + Angular)

This project is a **Loan Management System**.  
It includes a **.NET 8 Web API** backend and an **Angular frontend**.  
The solution demonstrates CRUD operations for managing loans and implements JWT-based authentication.

---

## 🚀 Tech Stack

### 🖥 Backend
- **.NET 8 Web API**
- **Entity Framework Core**
- **AutoMapper**
- **Dependency Injection**
- **JWT Authentication**
- **xUnit + Moq** for Unit Testing

### 🌐 Frontend
- **Angular 17**
- **TypeScript**
- **Bootstrap 5**
- **JWT Interceptor**
- **Reactive Forms**

---

## ⚙️ Backend Setup (.NET 8)

### 🧩 Project Structure
```
Fundo.Applications/
├── Fundo.Applications.Domain/
├── Fundo.Applications.Infrastructure/
├── Fundo.Applications.WebApi/
├── Fundo.Applications.Tests/
```

### 🔧 Configuration Steps

1. **Restore dependencies**
   ```bash
   dotnet restore
   ```

2. **Update database (if EF migrations are included)**
   ```bash
   dotnet ef database update --project Fundo.Applications.Infrastructure --startup-project Fundo.Applications.WebApi
   ```

3. **Run the API**
   ```bash
   dotnet run --project Fundo.Applications.WebApi
   ```

4. The API will run by default on:
   ```
   https://localhost:7291
   ```

---

### 🔐 Authentication (JWT)

The API uses **JWT tokens** for authentication.  
After successful login, include the token in the request headers:

```bash
Authorization: Bearer <your_token_here>
```

Example secured endpoint:
```
GET https://localhost:7291/api/Loan
```

---

### ✅ Unit Tests

Unit tests are implemented using **xUnit** and **Moq**.  
They cover key controller logic and validation scenarios for the `LoanController`.

To run tests:
```bash
dotnet test
```

---

## 🧭 Frontend Setup (Angular)

### 📁 Project Structure
```
loan-app/
├── src/
│   ├── app/
│   │   ├── models/
│   │   ├── services/
│   │   │   └── loan.service.ts
│   │   │   └── auth.interceptor.ts
│   │   ├── components/
│   │   ├── app.routes.ts
│   ├── environments/
│   ├── main.ts
```

### ⚙️ Install Dependencies
```bash
npm install
```

### ▶️ Run the Frontend
```bash
ng serve
```

The app will run at:
```
http://localhost:4200
```

---

## 🔑 JWT Integration (Frontend)

The `AuthInterceptor` automatically adds the JWT token to every request:

```typescript
@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const token = localStorage.getItem('jwtToken');
    if (token) {
      const cloned = req.clone({
        setHeaders: { Authorization: `Bearer ${token}` }
      });
      return next.handle(cloned);
    }
    return next.handle(req);
  }
}
```

The interceptor is registered in the app routes file:
```typescript
providers: [
  { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true }
]
```

---

## 🧠 Implementation Notes

- **LoanController** exposes CRUD endpoints for loan management.
- **IMapper** is injected for DTO transformations.
- **Unit tests** validate the business logic (e.g., null loans, updates, deletes).
- **Angular service (`loan.service.ts`)** includes token-based HTTP requests.
- **JWT authentication** secures both API and frontend requests.
---

## 🧩 Features Not Fully Implemented (Due to Time)

- User login UI (JWT token must be stored manually in localStorage).
- Validation messages and error handling in the UI.
---

## 🚧 Possible Improvements

If given more time, I would:
- Add a full **authentication UI** (login/logout).
- Implement **Role-based authorization**.
- Enhance the UI with **Angular Material** components.
- Add **Integration tests** and CI/CD pipeline with GitHub Actions.
---

## 🧪 Example Test Result

```bash
Test Run Successful.
Total tests: 6
Passed: 6
Failed: 0
```

---
✅ **All CRUD operations validated**  
✅ **JWT authentication integrated (frontend + backend)**
