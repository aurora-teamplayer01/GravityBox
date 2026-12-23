# COghe Pet Life · C14 · Bank Shot

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c14` · Campaign 14 · `Assets/Playable/COgheSlimeS114.unity` · `Room14.asset`.

Theo yêu cầu tự do chọn đường từ C11. Hai vách đàn hồi lệch nhau và cột gió thay cho hành trình đổi toa trên ray. [Bố trí cũ · Rail Hop](../../PetFlood/C14/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Áp dụng góc tới và đà bật thay cho chờ toa. Cú bắn đủ lực có thể nảy qua hai vách và thoát lên trên, còn C15 sẽ đổi phản ứng khi va từ nảy sang nứt vỡ.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C15 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Hai vách lò xo so le quanh cột gió. A ở bệ cao bên trái, B trên kính phải. Hai bệ phải có thể dùng để đổi góc về cửa.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                           *                     │
│                                                 E
│   ━━━━A━━━━━                                    │
│             ◆                                   │
│             ◆◆   ↑                              │
│              ◆                ━━━━━R━━━━━       │
│              ◆  *                               │
│              ◆   ↑     ◆◆                       B
│              ◆         ◆                        │
│                       ◆◆             ━━━━━━━    │
│                  ↑    ◆        *                │
│                      ◆◆                         │
│   S                                             │
─────────P─────────────────────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `◆` mặt nảy, `*` sao, `P` tăng lực, `R` điểm hồi. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Từ trái, nhắm mặt nghiêng ở nửa dưới hành lang | Hướng ngang đảo sau va, gió tiếp tục nâng | Nếu nảy lùi thấp, giảm góc hoặc đổi điểm xuất phát |
| Chọn hạ xuống A rồi sang B | Mỗi chốt giữ độc lập, đủ hai chốt mở E | Văng sang phải trước thì chạm B rồi lấy A |
| Từ gờ phải lấy độ cao để vào E | Cửa phải đón thân sau khi sáng cả hai chốt | Hụt lỗ có thể bám kính và đổi góc |

**Đường khác cần thử.** Vòng bằng mặt kính ngoài hai bên. Thử thêm một dây nảy khi kéo hết tầm có trợ lực và so với đường thường.

**Tình huống dễ kẹt.** Bắn chéo vào góc hai tấm, thử rời rãnh khi tốc độ giảm. Kiểm một lần tiếp xúc kéo dài không đếm nhiều lần nảy.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Hai mặt đàn hồi và quạt | Phản xạ theo pháp tuyến va chạm, vẫn giữ thành phần dọc mặt | Chuỗi nảy tính theo từng va tách biệt trong một lần thả |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Chớp ở đúng điểm chạm, phân biệt cú bật đơn và chuỗi nảy. Tránh lóe cả cặp tường khi chỉ chạm một bên. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Góc vào rãnh, hướng ra và việc giữ đà. Cần đo số lần nảy thực tế, không lấy số bệ làm độ khó.
- **Đoạn nên đo.** Nhiều va chạm trong một lần phóng, cột gió, thân đàn hồi và máy quay chuyển hướng. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C13 → C14 → C15. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/13`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
