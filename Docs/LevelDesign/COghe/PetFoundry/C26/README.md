# C26 · Luồng ấm / Hot Pulse

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C26) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c26`, save 26, cảnh `COgheSlimeS126.unity`, `Room26.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Khám phá nhiệt** · Nhìn dải giấy nghiêng trước khi quạt thổi. Chui qua lúc giấy rũ rồi tự khóa quạt từ phía sau. Sau C25, cần E5 với tổng tối thiểu 230 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 7470 × 2580 mm, gốc dưới trái. Tâm thân ban đầu (6030, 1197), cửa (7470, 1850). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P29 · d5 | 5175, 1480 | – |
| P30 · e5 | 5645, 1660 | 470 |
| P31 · f6 | 6135, 1820 | 490 |
| P32 · g7 | 6645, 1890 | 510 |
| P33 · h7 | 7175, 1840 | 530 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C26](route.svg)

Rộng 6410 × cao 2610 mm. Gốc đáy trái · xuất phát g2 · (5830, 840) · lấy trợ lực c2 · (4430, 840) · tâm lỗ (6410, 2390). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `g2 f2 e1 d1 c2 b3 a3 93 → nghỉ → 82 72 61 51 41 32 22 12 03 → nghỉ → 14 24 34 45 55 65 75 85 → nghỉ → 95 a6 b6 c6 d5 e5 f6 g7 h7`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `e1 22 e5`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Xem một nhịp | Gọi quạt từ xa. Chờ dải giấy ngừng rung, vượt cửa thứ nhất vào hốc mát. | G0 → G1 khi đủ `f2 d1` | Lõi cam chuyển sang ba khe rỗng khi quạt dừng. | Hứng về đầu |
| 2 · Khóa từ lưng | Đáp vào đĩa ở mép trong rồi vượt quạt hai theo hướng ngược, tì van dưới. | G1 → G2 khi đủ `72 12` | Quạt đầu tắt hẳn, bàn nâng ở góc trái chạy. | Giữ 93 |
| 3 · Đổi độ cao | Dùng tầng trên, đợi cánh quạt nằm ngang rồi bật tới hốc trên và gài chốt. | G2 → G3 khi đủ `14 75` | Cột nhiệt thứ ba thu vào vách. | Giữ 03 |
| 4 · Khép mạch | Bám theo ray trên, băng qua dốc, bật vào van hồi ngay phía trên cửa vào. | G3 → G4 khi đủ `95 f6` | Cả dải giấy rũ xuống, lộ cửa phải phía trên. | Giữ 85 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

Một tuyến qua các chốt. Thử đủ cả nhịp chờ an toàn lẫn đi liên tục. Có thể đổi điểm đáp trên kính giữa các chốt.

**Màng cách nhiệt ở c2**, tác dụng gần b3. Giảm một nửa nhiệt tích lũy trong lần đầu đi vào luồng, tối đa hai giây. Vẫn chịu lực quạt. **Bỏ qua viên** · Đứng ở kính mát đợi dải giấy rũ trọn nhịp rồi mới bật. Hốc 93 cho phép chờ vô hạn.

**Phục hồi** · Gió đẩy vào hốc phía trước mỗi quạt. Quá nhiệt đưa về hốc mát gần nhất đã chạm, giữ van. Thanh nhiệt chỉ tính lúc thật sự chạm khí nóng. Điểm nghỉ sau ba pha tại 93 · (3380, 1150) → 03 · (230, 1150) → 85 · (3030, 1770). Không có pha ngạt hoặc cắn. Nhiệt đầy trả về hốc mát. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| f2 · (5480, 840) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| d1 · (4780, 530) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| b3 · (4080, 1150) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| 93 · (3380, 1150) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| 72 · (2680, 840) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 51 · (1980, 530) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| 32 · (1280, 840) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| 12 · (580, 840) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 14 · (580, 1460) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| 34 · (1280, 1460) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| 55 · (1980, 1770) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| 75 · (2680, 1770) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 95 · (3380, 1770) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| c6 · (4430, 2080) | Dốc tím | Dài 260 mm, nghiêng 22°. Chỉ vùng tím trượt, hai đầu trả về kính khô. |
| f6 · (5480, 2080) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| g7 · (5830, 2390) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C26`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +720 XP lần đầu · +240 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 33 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 80–140 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | nhiệt 1.6 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Khóa cả hai quạt mà thanh nhiệt chưa tới nửa. Lần 2 · Chạm sao hai trong nhịp quạt thứ hai nghỉ. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 2 trường hợp tuyến và booster, 18 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Đóng ứng dụng ngay lúc giấy rung. Tiếp tục từ hốc mát, báo đủ nhịp trước luồng đầu tiên.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn đổi độ cao, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C27. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
