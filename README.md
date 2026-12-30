# FnLockHelper

> 🌐 **Trang giới thiệu & mô phỏng tương tác:** https://drak905.github.io/FnLockHelper/

Tiện ích **Fn Lock bằng phần mềm** nhỏ gọn (~24 KB) cho Windows 10/11, dành cho các dòng laptop không có phím/đèn Fn Lock phần cứng hoặc tùy chọn trong BIOS — mặc định khớp bố cục phím **COLORFUL L1 (Emdoor EM-336 / BIOS RPL336)**.

Không cần cài Python, Visual Studio hay phần mềm bên thứ ba: mã nguồn C# đơn tệp được biên dịch trực tiếp bằng `csc.exe` (.NET Framework 4.x) có sẵn trên Windows.

## Tính năng chính (`v1.0.0`)

- **Ưu tiên phím chức năng khi `Fn Lock = BẬT`** (không cần giữ `Fn`):
  - `F4` → Tắt / bật tiếng (`Mute`)
  - `F5` → Giảm âm lượng *(hiển thị OSD gốc của Windows)*
  - `F6` → Tăng âm lượng *(hiển thị OSD gốc của Windows)*
  - `F8` → Giảm độ sáng màn hình (`-5%`, OSD nổi không chiếm focus)
  - `F9` → Tăng độ sáng màn hình (`+5%`, chạy trên luồng nền mượt, không lag phím)
- **Tùy chọn mở rộng trong menu chuột phải khay hệ thống:**
  - `F7` → Chuyển màn hình (`Win + P`)
  - `F10–F12` → Điều khiển nhạc (`Bài trước` / `Phát-Tạm dừng` / `Bài sau`)
  - Bước chỉnh độ sáng: `5%` hoặc `10%`
- **Không phá vỡ phím tắt Windows:** Mọi tổ hợp có giữ `Ctrl`, `Alt`, `Shift`, `Win` (như `Alt + F4`, `Ctrl + F5`, `Shift + F10`, `Alt + F8..F12`...) đều hoạt động bình thường.
- **Bật/tắt nhanh:** Nhấn **`Ctrl + Alt + Esc`** (có chống nhấn lặp) hoặc nhấp chuột trái vào biểu tượng **`FN`** ở góc phải taskbar (`FN` xanh = BẬT, `F5` xám = TẮT).
- **Tự chạy cùng Windows:** Tự đăng ký qua `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` ở lần chạy đầu tiên (có thể bật/tắt ngay trong menu).
- **Hiển thị phiên bản** ngay trong menu chuột phải và thuộc tính file `.exe`.
- **Nâng cấp giữ nguyên cấu hình:** Chạy lại `CaiDat.bat` của bản mới sẽ tự dừng bản cũ, biên dịch lại và giữ nguyên `config.ini`.

## Bố cục phím mặc định (COLORFUL L1 / Emdoor EM-336)

| Phím | Chức năng khi Fn Lock BẬT | Mặc định |
|------|---------------------------|----------|
| `F4` | Tắt / bật tiếng (`Mute`) | Bật |
| `F5` | Giảm âm lượng | Bật |
| `F6` | Tăng âm lượng | Bật |
| `F7` | Chuyển màn hình (`Win + P`) | Tùy chọn |
| `F8` | Giảm độ sáng | Bật |
| `F9` | Tăng độ sáng | Bật |
| `F10` | Bài trước | Tùy chọn |
| `F11` | Phát / Tạm dừng | Tùy chọn |
| `F12` | Bài sau | Tùy chọn |

> `F1–F3` được giữ nguyên chức năng gốc. Các phím `F7`, `F10–F12` mặc định tắt để không ảnh hưởng `F11` (toàn màn hình) và `F12` (DevTools).

## Cách cài đặt / sử dụng

### Cách 1: Tự biên dịch từ mã nguồn (khuyên dùng)
1. Tải **`FnLockHelper_v1.0.0.zip`** từ mục [Releases](../../releases) (hoặc clone repo này).
2. Giải nén toàn bộ ra một thư mục.
3. Nhấp đúp **`CaiDat.bat`** → ứng dụng sẽ được biên dịch vào `%LOCALAPPDATA%\FnLockHelper` và chạy ngay.

### Cách 2: Chạy trực tiếp file `.exe`
1. Tải **`FnLockHelper.exe`** từ mục [Releases](../../releases).
2. Đặt vào một thư mục cố định (ví dụ `Documents\FnLockHelper` — không chạy trực tiếp trong `Downloads` hoặc bên trong file ZIP).
3. Nhấp đúp **`FnLockHelper.exe`**. *(Nếu Windows SmartScreen hiện cảnh báo do file chưa ký số, chọn **More info → Run anyway**.)*

> Trước khi cài, nên thử `Fn + Esc` hoặc kiểm tra BIOS máy tính — nếu máy hỗ trợ Fn Lock phần cứng thì ưu tiên dùng cách đó trước.

## Gỡ bỏ

- Nếu cài bằng `CaiDat.bat`: nhấp đúp **`GoBo.bat`**.
- Nếu dùng trực tiếp file `.exe`: chuột phải biểu tượng `FN` → bỏ chọn **Tự chạy cùng Windows** → **Thoát**, rồi xóa thư mục chứa `FnLockHelper.exe` và `config.ini`.

## Lưu ý

- Khi gắn **bàn phím rời USB**, phím `F` trên bàn phím rời cũng sẽ chịu ảnh hưởng của trạng thái Fn Lock. Nhấn **`Ctrl + Alt + Esc`** để tạm tắt khi cần.
- Với dòng laptop khác có thứ tự icon khác, chỉ cần chỉnh lại `HandleFnKey` trong `FnLockHelper.cs` rồi chạy lại `CaiDat.bat`.

## Lịch sử phiên bản

### `v1.0.0` (2026-12-30)
- Phiên bản đầu tiên cho COLORFUL L1 (Emdoor EM-336).
- Mặc định ánh xạ `F4` (Mute), `F5/F6` (Âm lượng), `F8/F9` (Độ sáng qua WMI + OSD không chiếm focus).
- Tùy chọn `F7` (`Win+P`) và `F10–F12` (Media) trong menu.
- Phím tắt bật/tắt nhanh `Ctrl + Alt + Esc`.
- Tự chạy cùng Windows, lưu cấu hình `config.ini`, hiển thị phiên bản trong menu và EXE metadata.
- Kèm `CaiDat.bat` và `GoBo.bat`.

## Giấy phép

Phát hành theo giấy phép [MIT](LICENSE).
