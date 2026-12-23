# C21 · Bé là chìa / Keyling

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C21) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c21`, save 21, cảnh `COgheSlimeS121.unity`, `Room21.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Khám phá** · Tìm chìa mãi không thấy, rồi nhận ra chính thân mình có thể trở thành chìa. Sau C20, cần E4 với tổng tối thiểu 120 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 5872 × 2900 mm, gốc dưới trái. Tâm thân ban đầu (492, 177), cửa (0, 1940). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P23 · 48 | 2076, 2250 | – |
| P24 · 38 | 1666, 2160 | 410 |
| P25 · 27 | 1236, 1990 | 430 |
| P26 · 17 | 786, 1830 | 450 |
| P27 · 07 | 316, 1860 | 470 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C21](route.svg)

Rộng 5010 × cao 2920 mm. Gốc đáy trái · xuất phát 00 · (230, 220) · lấy trợ lực 63 · (2330, 1150) · tâm lỗ (0, 2390). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `00 01 12 22 31 41 52 63 → nghỉ → 74 85 95 a4 b4 c5 d5 → nghỉ → c6 b7 a7 97 87 77 → nghỉ → 67 58 48 38 27 17 07`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `31 d5 58`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Đánh thức khuôn | Bật qua nguồn, hạ xuống bản in có hình răng. | G0 → G1 khi đủ `22` | Chìa dập nổi trên lưng và ổ bên kia nháy cùng đường viền. | Hứng về đầu |
| 2 · Mở khóa hai cách | Căn mặt phẳng vào ổ dưới răng lược, hoặc vòng xuống hai đĩa. | G1 → G2 khi đủ `52 b4/93 c3` | Một đèn chung sáng. Chìa tan và bàn nâng ra khỏi hốc. | Giữ 63 |
| 3 · Trở về tầng trên | Đón bàn nâng rồi vượt dốc tím từ phải sang trái. | G2 → G3 khi đủ `c6` | Vạch hơi chỉ rõ chiều băng qua, lỡ đà rơi vào khay. | Giữ d5 |
| 4 · Lộ cửa bên trái | Gài đĩa trần để mở khe bên trái, trở lại trên đầu điểm xuất phát. | G3 → G4 khi đủ `48` | Tấm che rút vào rãnh, thân bật qua vòng mint. | Giữ 77 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

**Hai đĩa** · 85 → 84 → 83 → 93 → a2 → b2 → c3 → c4 → c5. Dậm đĩa ở 93 rồi c3 để đóng cùng mạch. Vành ổ khóa thu lại khi mạch đã sáng.

**Thước ngắm ở 63**, tác dụng gần 74. Chỉ mặt chìa sẽ tì vào và hướng bật khỏi răng nghiêng. Vòng rỗng báo lệch mặt. **Bỏ qua viên** · Giữ nguyên dấu khi sượt, đáp lại từ gờ 63. Đĩa kép ở tầng dưới luôn mở.

**Phục hồi** · Khay dưới răng dẫn về 63. Cả hai đĩa giữ trạng thái. Nếu đã thắng bằng đĩa, chạm ổ không làm bàn nâng chạy lại. Điểm nghỉ sau ba pha tại 63 · (2330, 1150) → d5 · (4780, 1770) → 77 · (2680, 2390). Không có pha ngạt hoặc cắn. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| 22 · (930, 840) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| 52 · (1980, 840) | Khuôn chìa | Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng. |
| 74 · (2680, 1460) | Lược | Hai răng kính cố định, khe 240 mm, khay hứng rộng 320 mm. |
| b4 · (4080, 1460) | Ổ chìa | Ổ 220 mm chấp nhận mặt chìa lệch tối đa 30°. Khép viền rồi xóa dấu. |
| 93 · (3380, 1150) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| c3 · (4430, 1150) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| c6 · (4430, 2080) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| 87 · (3030, 2390) | Dốc tím | Dài 260 mm, nghiêng 22°. Chỉ vùng tím trượt, hai đầu trả về kính khô. |
| 48 · (1630, 2700) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 17 · (580, 2390) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C21`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +351 XP lần đầu · +117 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 27 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 60–105 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | Cho phép dừng tại bệ trước từng rãnh | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Tự mở ổ trước khi đĩa thứ hai sáng. Lần 2 · Lấy sao hai ở mép đĩa rồi tự quay về phía ổ. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 4 trường hợp tuyến và booster, 24 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Chạm một đĩa, quay lên ổ rồi dậm đĩa còn lại. Chỉ ghi một lần mở khóa.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn trở về tầng trên, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C22. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
