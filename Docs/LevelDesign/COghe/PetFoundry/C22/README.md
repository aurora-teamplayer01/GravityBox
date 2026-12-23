# C22 · Cánh cửa nặng / Doorstop

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C22) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c22`, save 22, cảnh `COgheSlimeS122.unity`, `Room22.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Ứng dụng** · Đường lên là cánh cửa nặng vừa được chính COghe kê lên. Sau C21, cần E4 với tổng tối thiểu 120 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 6528 × 2950 mm, gốc dưới trái. Tâm thân ban đầu (5830, 1087), cửa (5028, 0). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P24 · 91 | 2870, 260 | – |
| P25 · a0 | 3292, 360 | 422 |
| P26 · b0 | 3734, 235 | 442 |
| P27 · c0 | 4196, 160 | 462 |
| P28 · d0 | 4678, 220 | 482 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C22](route.svg)

Rộng 6060 × cao 2300 mm. Gốc đáy trái · xuất phát g2 · (5830, 840) · lấy trợ lực a2 · (3730, 840) · tâm lỗ (4780, 0). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `g2 f1 e2 d2 c1 b1 a2 93 → nghỉ → 84 74 65 55 44 34 24 → nghỉ → 13 12 22 32 42 52 62 72 → nghỉ → 82 91 a0 b0 c0 d0`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `c1 24 a0`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Nhấc lá chắn | Bật tới đĩa thấp, nhìn rãnh tam giác lộ bên dưới rồi nhận dấu nêm. | G0 → G1 khi đủ `d2 b1` | Chốt dừng hở. Cửa không ép thân dù chờ lâu. | Hứng về đầu |
| 2 · Chèn một vật | Tì nêm từ bên phải hoặc đẩy thùng theo ray trên. | G1 → G2 khi đủ `93 55/66 46` | Rãnh bắt nêm và thả thân ra ở bệ trước cửa. | Giữ 93 |
| 3 · Đi trên cửa | Đón bàn hạ, chạm đĩa gập lá chắn thành cầu nằm ngang rồi bật qua mép trơn. | G2 → G3 khi đủ `13 32` | Đèn trên bản lề đổi từ chấm sang vòng liền khi cầu đứng yên. | Giữ 24 |
| 4 · Rơi có chủ đích | Bật xuống đĩa cuối, đi dưới đường khi nãy và thả qua sàn. | G3 → G4 khi đủ `91` | Hố mint ở đáy hiện qua kính trước cú cuối. | Giữ 72 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

**Đẩy thùng** · 74 → 75 → 76 → 66 → 56 → 46 → 36 → 35 → 34. Đẩy thùng từ 66 tới đế chặn 46. Piston khóa ở cùng nấc rồi mở lối 34.

**Thước ngắm ở a2**, tác dụng gần 55, 66. Cho thấy cạnh nêm chạm rãnh, hoặc hướng lực thùng nếu dành cho tuyến cao. Chỉ tiêu ở lần ngắm vật tương thích. **Bỏ qua viên** · Đĩa gọi cạnh rãnh kéo cửa trở lại nấc chờ. Nêm in lại miễn phí.

**Phục hồi** · Hụt rãnh thì khay đưa về chân nêm. Thùng chạy quá đế tự trượt về vạch, cửa chỉ gập khi vùng quét trống. Điểm nghỉ sau ba pha tại 93 · (3380, 1150) → 24 · (930, 1460) → 72 · (2680, 840). Không có pha ngạt hoặc cắn. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| d2 · (4780, 840) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| b1 · (4080, 530) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 93 · (3380, 1150) | Khuôn nêm | Đế 240 mm in nêm. Một góc nhô ra đánh dấu mặt tì. |
| 74 · (2680, 1460) | Lược | Hai răng kính cố định, khe 240 mm, khay hứng rộng 320 mm. |
| 55 · (1980, 1770) | Rãnh | Rãnh 220 mm nhận nêm hoặc kiện đúng ID theo mạch. Đẩy chốt 32 mm. |
| 66 · (2330, 2080) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. |
| 46 · (1630, 2080) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 13 · (580, 1150) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| 32 · (1280, 840) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 62 · (2330, 840) | Dốc tím | Dài 260 mm, nghiêng 22°. Chỉ vùng tím trượt, hai đầu trả về kính khô. |
| 91 · (3380, 530) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| c0 · (4430, 220) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C22`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +405 XP lần đầu · +135 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 28 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 64–112 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | Cho phép dừng tại bệ trước từng rãnh | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Dùng thùng thay nêm. Lần 2 · Đưa thùng vào đế ngay cú đẩy đầu. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 4 trường hợp tuyến và booster, 32 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Đặt thùng vào rãnh khi nêm vẫn trên người. Lưu lúc cửa mới bắt đầu gập, tải lại phải ở bệ an toàn.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn đi trên cửa, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C23. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
