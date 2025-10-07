# Dev Script

Script **`dev.ps1`** giúp tự động hóa các tác vụ.**.

---

## Yêu cầu môi trường

* **PowerShell 7+** (Windows, macOS hoặc Linux)
* **.NET 8 SDK** (hoặc tương thích)
* Quyền cài global tool nếu `dotnet-ef` chưa được cài.
* Cơ sơ dữ liệu: **MySQL**

---

## Cách sử dụng

Chạy script trong terminal (PowerShell):

```powershell
./dev.ps1 <flag>
```

Ví dụ:

```powershell
./dev.ps1 build
```

---

## 📜 Các lệnh khả dụng

| Flag      | Mô tả                                                     | Câu lệnh nội bộ                                                                       |
| --------- | --------------------------------------------------------- | ------------------------------------------------------------------------------------- |
| `build`   | Biên dịch toàn bộ solution.                               | `dotnet build`                                                                        |
| `migrate` | Xóa migration cũ (nếu có) và tạo mới `InitialCreate`.     | `dotnet ef migrations add InitialCreate -p SM.Infrastructure -s SM.API -o Migrations` |
| `initdb`  | Áp dụng migration mới nhất vào database.                  | `dotnet ef database update -p SM.Infrastructure -s SM.API`                            |
| `drop`    | Xóa database hiện tại.                                    | `dotnet ef database drop --force -p SM.Infrastructure -s SM.API`                      |
| `seed`    | Chạy seeder để đổ dữ liệu mẫu vào database.               | `dotnet run --project SM.API --seed`                                                  |
| `reset`   | Reset hoàn toàn database (drop → migrate → seed).         | Thực hiện tuần tự 3 bước trên.                                                        |
| `run`     | Chạy API ở chế độ watch (hot reload) với profile `https`. | `dotnet watch run --launch-profile https --project SM.API`                            |
| `help`    | Hiển thị hướng dẫn sử dụng.                               | —                                                                                     |

---

## Quy trình khởi tạo dự án lần đầu

| Hành vi                    | Lệnh                |
| ---------------------------| ------------------- |
| Build dự án                | `./dev.ps1 build`   |
| Tạo Migration              | `./dev.ps1 migrate` |
| Tạo Database               | `./dev.ps1 initdb`  |
| Seed dữ liệu               | `./dev.ps1 seed`    |
| Chạy API với hot reload    | `./dev.ps1 run`     |

Trong quá trình phát triển mà có sự điều chỉnh mới về Table trong Database:
```
./dev.ps1 migrate
```

Khôi phục dữ liệu trong Database, chạy:
```
./dev.ps1 reset
```

---

## Ghi chú

* Script tự dừng nếu lệnh con (`Exec`) bị lỗi.
* Mọi lệnh được hiển thị trước khi chạy giúp dễ debug.

---

## Debug

Nếu PowerShell bị chặn thực thi script, chạy:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

Rồi thử lại lệnh:

```powershell
./dev.ps1 help
```
