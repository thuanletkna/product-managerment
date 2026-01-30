# Product Management System 

This repository contains a Product Management system for a **fashion e-commerce application**, including both **backend APIs** and an **admin front-end UI**.

The project focuses on designing a scalable, strongly consistent product domain, supporting categories, products, variants (SKUs), inventory, attributes, and sales channels.

---

## Tech Stack

### Backend

* **Framework**: ASP.NET Core
* **ORM**: Entity Framework Core
* **Database**: SQL Server / PostgreSQL
* **Architecture**: RESTful APIs, aggregate-based updates

### Front-end

* **Framework**: Angular
* **UI Library**: `ng-zorro-antd` `^18.2.1`
* **Language**: TypeScript
* **Form Handling**: Reactive Forms

---

## How to Run

### 1. Backend

```bash
cd backend

dotnet restore
dotnet run
```

The API will be available at:

```
http://localhost:7004
```

---

### 2. Front-end

```bash
cd frontend

yarn
yarn start
```

The admin UI will be available at:

```
http://localhost:4200
```

---

## Notes

This project was created as part of a demo. The focus is on **system design, data consistency, and clean integration between front-end and backend**, rather than UI styling or advanced infrastructure.
