# COghe Pet Life · C18 · Pulse Gate

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c18` · Campaign 18 · `Assets/Playable/COgheSlimeS118.unity` · `Room18.asset`.

Theo yêu cầu tự do chọn đường từ C11. Hai cửa lệch pha trên một đường bắn thay cho việc chờ phao. Cửa chuyển động độc lập với khóa lỗ thoát. [Bố trí cũ · Float Ferry](../../PetFlood/C18/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Một cú phóng xuyên hai cửa là khoảnh khắc chính. Khác với dòng chảy liên tục ở C17, người chơi có thể dừng quan sát cả chu kỳ rồi quyết định cú phóng. C19 thay cửa theo thời gian bằng phản xạ theo góc.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C19 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Hai cửa mở từ dưới lên, trên mỗi cửa là phần kính cố định. Luồng gió thấp chạy qua cả hai. Chốt A ở vách phải, chốt B trên bệ cao giữa cửa.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                 ━━━B━━━                         │
│        *                                        E
│                                                 │
│               █            █      *             │
│               █            █                    │
│               █            █                    │
│               █            █                    │
│               █            █        ━━━━R━━━━   │
│               ╫            ╫                    │
│               ╫            ╫                    │
│               ╫      *     ╫                    A
│   S           ╫            ╫                    │
───────P────K──────────!───────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `█` vách kính, `╫` cửa trượt, `*` sao, `P` tăng lực, `K` khiên, `R` điểm hồi, `!` laser.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Đợi khe đầu đủ rộng rồi phóng thấp trong luồng gió | Qua cả hai cửa trước khi chúng đóng, ngừng ở vùng an toàn bên phải | Nếu chỉ qua cửa đầu thì tránh đứng lâu trên laser giữa hai cửa |
| Lấy A rồi bám lên kính phải, đổi góc từ trần để thả xuống B | A và B đồng thời sáng, E mở độc lập với chu kỳ cửa | Rơi vào giữa hai cửa thì đợi chu kỳ kế tiếp hoặc quay lên cao |
| Bắn chéo về lỗ phải, vượt phần kính cố định | Lỗ vẫn mở khi cửa dưới đóng | Hụt thì lấy lại đà từ bệ R hoặc kính phải |

**Đường khác cần thử.** Vòng qua phía trên, hạ xuống B trước rồi tới A. So số lần thử khi đi vòng với việc chọn nhịp bắn qua cặp cửa.

**Tình huống dễ kẹt.** Cố tình thả muộn, dừng thân ngay ngưỡng trong pha đóng rồi bật lùi. Không được kẹp đuôi hay đổi vị trí nhân vật để vượt cửa.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Cặp cửa trượt lệch pha, gió bên dưới | Khe hai cửa có khoảng mở giao nhau. Cửa giữ mép trước hạt cuối khi sắp đóng | Đóng mở theo đồng hồ mô phỏng, không đổi cờ A và B |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Phải thấy khác biệt giữa chu kỳ hai cửa, đường gió mở ra khi cửa rút. Cần đọc được laser giữa hai vách ngay khi lỡ một nhịp. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Căn pha chứ không đua số lần kéo. Đo riêng tỷ lệ xuyên cả hai cửa, xuyên một cửa rồi tự thoát và chọn đường trên.
- **Đoạn nên đo.** Hai collider thu ngắn trong khi 32 hạt vượt ngưỡng, luồng gió và laser cùng cập nhật. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C17 → C18 → C19. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/17`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
