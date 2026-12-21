# Space Shooter 3D — Lab 02: Game UI & Animation (DOTween)

**Sinh viên thực hiện:** Nguyễn Duy Huy  
**Môn học:** Lập trình Game Unity 3D  
**Nền tảng & Công cụ:** Unity (C#), Unity Input System, DOTween, Visual Studio  

---

## 1. Giới thiệu dự án

Dự án nâng cấp từ gameplay **Space Shooter 3D (Lab 01)** bằng việc bổ sung hệ thống giao diện người dùng (UI) hoàn chỉnh cho vòng đời một trò chơi: **Start Screen**, **Loading Screen**, **Gameplay HUD**, **Pause Popup** và **Result / Game Over Popup**.  

Toàn bộ chuyển động UI sử dụng **DOTween**, hỗ trợ đổi **bảng màu (Theme)** theo thời gian thực trên cả 3 màn hình, lưu trạng thái cài đặt và kỷ lục bằng `PlayerPrefs`, duy trì nhạc nền xuyên suốt các scene, đồng thời giữ nguyên khả năng chạy độc lập của scene `Lab01_Game`.

---

## 2. Các tính năng đã triển khai

### a. Start Screen (`Start.unity`)
* Hiển thị tên trò chơi, **High Score** (đọc từ `PlayerPrefs`), nút **Play** và nút **Settings**.
* **Settings Popup:**
  * Hỗ trợ chuyển đổi giữa các bảng màu (**Theme**) và cập nhật màu giao diện ngay lập tức cho tất cả màn hình thông qua `ThemeApplier`.
  * Nút bật/tắt nhạc nền (**Music ON/OFF**).
  * Tự động lưu lựa chọn Theme và trạng thái nhạc nền vào `PlayerPrefs` để khôi phục khi mở lại game.

### b. Loading Screen (`Loading.unity`)
* Chuyển cảnh từ `Start` sang `Game` bất đồng bộ bằng `SceneManager.LoadSceneAsync`.
* Tích hợp thanh tiến trình (`Slider`) và hiệu ứng xoay biểu tượng loading liên tục bằng **DOTween**.

### c. Game Screen — HUD & Pause (`Game.unity`)
* **Event-driven HUD:** `HubManager` lắng nghe các sự kiện `OnScoreChanged`, `OnLivesChanged`, `OnGameOver` từ `GameManager` (không đọc giá trị mỗi khung hình trong `Update`).
* Hiển thị thanh máu tàu (`Image` kiểu `Filled`), điểm số hiện tại và đồng hồ đếm thời gian chơi (`mm:ss`).
* **Pause Popup:** Bấm nút Pause để tạm dừng thời gian (`Time.timeScale = 0`) và mở bảng tùy chọn **Resume**, **Replay**, **Home**.
* **Chống bắn nhầm UI:** Kiểm tra `EventSystem.current.IsPointerOverGameObject()` và trạng thái `IsPaused` / `IsGameOver` trước khi khai hỏa để tàu không bắn khi người chơi nhấn nút trên giao diện.

### d. Game Over & New Record
* Khi hết mạng, `GameManager` kích hoạt sự kiện `OnGameOver` và mở **Result Popup** hiển thị điểm ván chơi, điểm cao nhất (`High Score`), cùng hai nút **Replay** và **Home**.
* Khi điểm đạt được vượt kỷ lục cũ, hệ thống hiển thị thông báo **New Record** và lưu kỷ lục mới vào `PlayerPrefs`.

### e. Hiệu ứng DOTween & Responsive Layout
* **DOTween Animations:** Hiệu ứng phóng to/làm mờ khi mở/đóng popup (`PopupAnimator`), hiệu ứng nhún phản hồi khi nhấn nút (`ButtonPunchDOTween`) và hiệu ứng nảy (`DOPunchScale`) mỗi khi tăng điểm.
* **Responsive UI:** Cấu hình `CanvasScaler` (`Scale With Screen Size`, `1920x1080`, `Match = 0.5`) kết hợp hệ thống Anchor chuẩn, hiển thị đầy đủ, không cắt hay chồng chéo trên cả hai tỉ lệ màn hình **16:9** và **20:9**.

### f. Âm thanh xuyên Scene
* `SettingsManager` sử dụng `DontDestroyOnLoad` để giữ `AudioSource` nhạc nền phát lặp lại liên tục, không bị ngắt quãng khi chuyển giữa `Start`, `Loading` và `Game`.

---
