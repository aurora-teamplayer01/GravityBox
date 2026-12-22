# COghe · Candy Vault · Linh hoạt

17/12/2026 · [Mẫu](../LEVEL_TEMPLATE.md) · [Quy tắc](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Phong cách](../../../ArtDirection/COghe/STYLE_RULES.md) · [Mô phỏng](../../../../Studies/PetLife/Assets/Arcade/CandyVault.cs) · [Kiểm chứng](../../../Verification/COghePetLife/PlayLab/README.md)

## 1. Định danh và phạm vi

PetCandyVault · Pet Life · [v3 · 21/12/2026](../../../Verification/COghePetLife/MiniPhysics/README.md) · Đã kiểm tra trong bản Unity trên macOS. Dùng COgheHome do LifeBuild dựng, lớp LifeArcade và bộ vẽ PetUI. Có bốn bài Linh hoạt từ E1 và một lượt chơi tự do trong Play Lab. Cơ thể 3D, toạ độ điều khiển trong mặt phẳng. Giữ các bài tập cũ và Spatial.

[Ảnh E1–E4 bản v2](../../../Verification/COghePetLife/MiniGames/review.html) · [Kiểm tra tích hợp, năng lượng và điểm thưởng](../../../Verification/COghePetLife/MiniGames/README.md)

## 2. Trải nghiệm

Học kéo ngược và nhả. Người chơi có thể thử nảy ở vách để đến từ góc khác. Tự chọn giữa đường ngắn và đường nhiều lần nảy để ghi điểm. Hướng dẫn nằm ở đáy, đường chấm và ánh sao xác nhận đường ngắm.

| Mở từ | Mục tiêu | Bố trí | Kỹ năng |
|---|---|---|---|
| E1 | 2 viên | Hai viên kẹo đứng yên, đổi hướng chéo sau lần bắt thứ nhất | Kéo ngược đến khi sao lóe sáng rồi thả |
| E2 | 4 viên | Kẹo đứng yên, trống xuất hiện trên đường đi từ viên thứ hai | Kích hoạt trống ở viên 2 và 4. Viên 3 có thể đi vòng |
| E3 | 6 viên | Hai đích di chuyển trên sân trống rồi bốn đích di chuyển sau trống | Ngắm đón đầu theo vệt chấm, mở khoá ở viên 3, 5 và 6 |
| E4 | 8 viên | Hai đường có một trống rồi sáu đường có hai trống, viên cuối lắc ngang tới 78 đơn vị mỗi bên | Viên 4, 7 và 8 cần cả hai trống. Các viên khác cần đúng trống sáng |

Mỗi bài sau cần thắng bài trước cùng hệ. Dấu tay ở E1 và E2 minh họa một cú kéo bắt được viên đầu. E3 và E4 để người chơi tự canh đích đang chuyển động. Trong Play Lab giữ đường gốc với trống từ viên thứ ba và kẹo chuyển động từ viên thứ tư.

## 3. Hình học, camera và cử chỉ

Khung dọc 390 × 844 trong safe area, chính diện. Bảng trên, sân y 135–724, gợi ý và Restart ở dưới. Xoay camera không áp dụng. Phác thảo tư thế đầu, ô vuông là giới hạn kính.

```
  x 43                              347
  y183 ┌────────────────────────────┐
       │                            │
       │                kẹo 282,414 │
       │              ↗             │
       │      COghe 92,584          │
       │           ↙ kéo            │
   678 └────────────────────────────┘
```

Đặt tay ở bất kỳ đâu trong sân, kéo tối đa 131 đơn vị, nhả kể cả ở ngoài sân. Đủ hơn 13 đơn vị mới phóng. Các điểm kẹo tiếp theo của Play Lab ở gần (122,239), (258,586), (283,247), (92,541), (118,233), (295,534), (166,312). Từng bài có đường riêng, mỗi phần tử `Gate` lưu tâm kẹo, biên độ lắc và tâm từng trống. Đảo bố cục sau mỗi lần qua bài. Không có thao tác chọn vật liệu, cửa thoát hay cắt đôi.

## 4. Lời giải và phục hồi

| Lệnh | Biến đổi | Phản hồi và sửa sai |
|---|---|---|
| Kéo xuống trái ở lần đầu | Thân ép vào hai neo, hướng bay lên phải | Ngắn quá thì thu mình lại. Kéo về nơi chạm để bỏ |
| Nhắm đường chấm qua vòng kẹo, thả | Phóng theo lực, trọng lực kéo xuống | Trượt đáy hoặc bay quá 1,84 giây thì dây kéo về neo cũ |
| Qua trống, dùng biên đổi hướng | Chạm vùng bắt khi mở đủ khoá thì dịch neo sang kẹo | Giữ các viên trước, nới bán kính tối đa 12 sau ba lần hụt |
| Bắt viên cuối của bài | Kết thúc một lần | Nhận thưởng ở phần luyện tập hoặc trở về sảnh chơi thử |

## 5. Hệ thống

Thân tích lực tại vị trí kéo. Sau khi nhả, dây tăng tốc tới neo rồi thân rời dây với đúng vận tốc đầu của đường ngắm. Trống lún theo va chạm. Mỗi trống có tia chớp phải được chạm thực sự. Nảy tường không mở khoá. Nếu hụt viên kẹo, trống đã kích hoạt vẫn sáng cho cú tiếp theo.

Mỗi phát dùng bước cố định 1/120 giây và cùng hàm tích phân cho đường ngắm lẫn đường bay. Bật tường, trần, vòng đệm bán kính tiếp xúc 49. Gia tốc 616 đơn vị/giây². Vùng bắt gốc 39. Va chạm thay vận tốc theo pháp tuyến. Khi đang ngắm, đường dự báo giả định nhả ở đúng thời điểm hiện tại, kẹo vẫn di chuyển cho tới khi nhả. Mất focus huỷ kéo và tạm dừng. Không có đường đi tự động trong bản iOS.

## 6. Hình ảnh và âm thanh

Tay kéo giãn, thân dẹt, mắt nhìn kẹo. Thân nảy theo vận tốc dọc, nghiêng theo tốc độ ngang. Vệt xanh ngọc, kẹo hồng, trống hổ phách. Giọng nhận lệnh và tiếng xé gió tách khỏi tiếng va trống và nốt thưởng. Hiệu ứng đọc mô phỏng.

## 7. Độ khó và chi phí

Một lần bắt được 100 điểm, thưởng 30 nếu chưa hụt viên ấy, thêm 25 cho mỗi lần nảy trong cú bắt, tối đa ba lần. Giới hạn hai trống, 13 mẫu vệt bay, 190 bước xem trước. Không dựng collider hay mesh riêng cho từng chấm.

## 8. Kiểm tra

Kết quả v3 nằm trong [bảng kiểm tra](../../../Verification/COghePetLife/MiniPhysics/README.md). Dưới đây là cách thử và kết quả lịch sử v2.

Chạy bộ arcade trên Mac. Kiểm tra đường thẳng, nảy, đích chuyển động, chơi lại đối xứng, quay lại sau khi mất focus, Restart, tắt âm. Kiểm tra riêng 40 phương án × 6 tốc độ khung hình. Lần đầu có 4 đường thử không kết thúc. Sau khi đồng bộ bước vật lý, điều chỉnh vị trí đệm và giờ thả của bài thử, cả 240 đường đều hoàn tất.

Kiểm tra v2 ngày 17/12/2026 bằng bộ chạy C# tạm dùng UnityEngine.CoreModule, PetTouch và mô phỏng thật với lớp vẽ rỗng. 48 seed từ −8 đến 39, 13/15/30/60/90/120 Hz, bốn bài và chế độ gốc, mỗi cấu hình hai đường thử. Đường thứ hai hủy, kéo quá ngắn, thử từ chối bắt đầu rồi phóng xuống đáy trước khi phục hồi. Cả 2.880 lượt đều thắng và chỉ xác nhận chi phí thành công một lần. Thêm 512 lượt cử chỉ ngẫu nhiên trước lời giải ở 15/30/60/120 Hz, cả 512 đều phục hồi. Cú kéo minh họa E1 và E2 bắt đúng viên đầu trong cả 256 lần kiểm tra.

## 9. Thiết bị

Mục tiêu iPhone 13 Pro Max. Xem [kết quả](../../../Verification/COghePetLife/PlayLab/README.md). Tần số mô phỏng không phản ánh FPS trên máy. Cần người chơi đánh giá độ dễ ngắm, độ nảy, tiếng va chạm và cảm giác canh đích.

## 10. Tích hợp

Lưu bài tập theo hệ Linh hoạt (1), cấp bài 0–3. Lần phóng hợp lệ đầu tiên mới gọi `StartMove`. Phần luyện tập quản lý chi phí, điểm kỹ năng và kỷ lục từng bài. Play Lab (`tier = -1`) vẫn chỉ giữ điểm trong phiên, không XP, không trừ năng lượng.
