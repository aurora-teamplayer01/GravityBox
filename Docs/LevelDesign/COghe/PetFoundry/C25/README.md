# C25 · Ổ khóa sống / The Blink

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C25) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c25`, save 25, cảnh `COgheSlimeS125.unity`, `Room25.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Trùm giữa chương** · Nhìn con ngươi trên ổ khóa để biết khi nào nên bắn chìa. Đường đối trọng dành cho người thích tìm lối vòng. Sau C24, cần E4 với tổng tối thiểu 120 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Không chỉ đường hoặc bật gợi ý nghiệm. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 6748 × 3050 mm, gốc dưới trái. Tâm thân ban đầu (195, 197), cửa (6748, 2010). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P28 · c5 | 4527, 1840 | – |
| P29 · d4 | 4985, 1640 | 458 |
| P30 · e4 | 5463, 1570 | 478 |
| P31 · f5 | 5961, 1760 | 498 |
| P32 · g6 | 6479, 1940 | 518 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C25](route.svg)

Rộng 6060 × cao 2610 mm. Gốc đáy trái · xuất phát 01 · (230, 530) · lấy trợ lực 52 · (1980, 840) · tâm lỗ (6060, 2080). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `01 12 22 33 43 52 62 73 84 → nghỉ → 75 65 55 45 35 25 15 06 → nghỉ → 17 27 37 47 57 67 77 87 → nghỉ → 97 a6 b6 c5 d4 e4 f5 g6`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `33 17 e4`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Kéo hạ bàn | Đẩy kiện lên cốc ròng rọc rồi bám vạch hổ phách để đón máy in. | G0 → G1 khi đủ `22 43 62` | Đối trọng xuống, mi mắt mở đều theo nhịp quả cân. | Hứng về đầu |
| 2 · Đọc cái chớp | Bắn qua hai răng lược lúc mi mở, hoặc cân tải ở hành lang trên. | G1 → G2 khi đủ `84 45 15/56 36 15` | Con ngươi nở thành vòng có lỗ, nhả van phao. | Giữ 84 |
| 3 · Cưỡi phao | Tì van cho phao nâng thân lên, quay lại phía phải để khóa ray. | G2 → G3 khi đủ `27 57 77` | Phao dừng ở đỉnh tách khỏi mép nước. | Giữ 06 |
| 4 · Qua cầu trượt | Lách răng lược trên ray, từ dải thứ hai đổi hướng tới bệ cuối rồi thoát bên phải. | G3 → G4 khi đủ `c5` | Mi mở theo từng lần đáp. Kẹo xuất hiện phía ngoài vòng. | Giữ 87 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

**Cân tải** · 65 → 66 → 56 → 46 → 36 → 26 → 25. Đẩy quả cân ở 56 sang 36. Hai vai cân bằng nhau mở chung ổ và chốt đường tới phao.

**Gel bám ở 52**, tác dụng gần 62. Dải 62 giữ thêm 0,75 giây trong lúc ngắm bàn in đang hạ. Vòng ngoài biểu thị phần dư. **Bỏ qua viên** · Quan sát thang từ 52, đợi nó hạ tới vạch rồi mới lên dải. Bệ hứng dưới dải luôn gọi lại được.

**Phục hồi** · Mi khép khi đang tới chỉ tạo một cú nảy mềm vào khay. Sau bốn giây giậm chân, quả cân trở về đầu ray. Phao chạy lại khi bến trống. Điểm nghỉ sau ba pha tại 84 · (3030, 1460) → 06 · (230, 2080) → 87 · (3030, 2390). Không có pha ngạt hoặc cắn. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| 22 · (930, 840) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. |
| 43 · (1630, 1150) | Đối trọng | Cốc nhận kiện hạ 250 mm. Bàn phía kia nhô lên 250 mm, chốt khi dừng. |
| 62 · (2330, 840) | Vân bám | Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân. |
| 84 · (3030, 1460) | Khuôn chìa | Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng. |
| 55 · (1980, 1770) | Lược | Hai răng kính cố định, khe 240 mm, khay hứng rộng 320 mm. |
| 45 · (1630, 1770) | Ổ sống | Mở 2,2 s, chớp báo 0,7 s rồi khép 1 s. Nhận chìa và giữ mở nếu đang có thân. |
| 56 · (1980, 2080) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. |
| 36 · (1280, 2080) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 15 · (580, 1770) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 27 · (930, 2390) | Phao | Phao kín trên piston nổi 280 mm. Nước chỉ ở dưới mặt phao, không vào trạng thái lặn. |
| 57 · (1980, 2390) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 77 · (2680, 2390) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| a6 · (3730, 2080) | Lược | Hai răng kính cố định, khe 240 mm, khay hứng rộng 320 mm. |
| c5 · (4430, 1770) | Vân bám | Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân. |
| f5 · (5480, 1770) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C25`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +624 XP lần đầu · +208 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 32 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 76–133 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | bám 1.8 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Cân tải thay cho xuyên mi. Lần 2 · Qua mi rồi trở lại bằng phao trong một chu kỳ nổi. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 4 trường hợp tuyến và booster, 44 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Bắn trúng mi ở khung hình nó định đóng. Thử hạ cân và chạm mi trong cùng bước vật lý, cầu chỉ chạy một lần.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn cưỡi phao, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C26 khi đạt E5. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
