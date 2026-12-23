# C29 · Tách dòng / Dry Dock

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C29) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c29`, save 29, cảnh `COgheSlimeS129.unity`, `Room29.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại cùng bình oxy. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Tái sử dụng vật** · Một thùng nổi giúp leo khỏi bể. Đẩy chính thùng đó vào đường hơi để qua khoang khô. Sau C28, cần E5 với tổng tối thiểu 230 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 8968 × 2610 mm, gốc dưới trái. Tâm thân ban đầu (180, 1997), cửa (8698, 0). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P32 · i4 | 6263, 1040 | – |
| P33 · j3 | 6769, 820 | 506 |
| P34 · k2 | 7295, 595 | 526 |
| P35 · k1 | 7841, 365 | 546 |
| P36 · k0 | 8407, 180 | 566 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C29](route.svg)

Rộng 7460 × cao 2300 mm. Gốc đáy trái · xuất phát 05 · (230, 1770) · lấy trợ lực 82 · (3030, 840) · tâm lỗ (7230, 0). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `05 15 24 34 44 53 62 72 82 → nghỉ → 71 61 51 41 31 21 12 23 33 → nghỉ → 43 54 64 74 84 95 a5 b4 c4 → nghỉ → d4 e5 f5 g6 h5 i4 j3 k2 k1 k0`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `24 31 i4`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Đưa phao về | Mở van chia, lặn vào chốt dẫn phao về phía thùng. Dừng tại túi bên phải. | G0 → G1 khi đủ `15 34 72` | Phao trống trượt về bến. Thùng còn nằm sau chốt trong nước. | Hứng về đầu |
| 2 · Giải phóng kiện | Băng qua đàn cá, thở ở giữa, mở neo để đúng thùng đó trôi lên phao. | G1 → G2 khi đủ `21 12 33` | Dấu hai sọc trên kiện giữ nguyên khi lên mặt nước. | Giữ 82 |
| 3 · Đổi môi trường | Đẩy kiện lên toa qua cửa sấy, theo nó tới hốc mát. Đổi sang nhiệt sau khi cả thân đã ra khỏi nước. | G2 → G3 khi đủ `54 74` | Khay đóng phía sau, nhiệt chỉ bắt đầu ở vòi cam. | Giữ 33 |
| 4 · Dùng lại kiện | Đẩy tiếp tới ổ d4 để bịt luồng A, đợi vòi B nghỉ, mở chốt đáy ở cuối ray. | G3 → G4 khi đủ `d4 j3` | Vòi A đóng nhờ kiện và cầu hạ. Vòi B vẫn giữ nhịp riêng. | Giữ c4 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

Một tuyến qua các chốt. Thử đủ cả nhịp chờ an toàn lẫn đi liên tục. Có thể đổi điểm đáp trên kính giữa các chốt.

**Mồi sáng ở 82**, tác dụng gần 61. Hút đàn cá khi chuyển hướng từ 71. Vào hốc 41 để hồi oxy, không mang mồi qua cửa khô. **Bỏ qua viên** · Đợi đàn chui qua lưới bên phải rồi rời 82. Đi tiếp qua 61 mà không dừng.

**Phục hồi** · Chạm đĩa gọi ở bến gần nhất để kéo lại cùng kiện khi đường quét trống. Nếu lỡ toa khi qua cửa, đĩa bên khô gọi lại cùng ID. Hốc không có nước nằm giữa hai loại nguy cơ. Điểm nghỉ sau ba pha tại 82 · (3030, 840) → 33 · (1280, 1150) → c4 · (4430, 1460). Hết khí hoặc bị cá cắn thì dừng và đợi Retry, giữ vé. Nhiệt đầy trả về hốc mát. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| 15 · (580, 1770) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| 34 · (1280, 1460) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 53 · (1980, 1150) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| 72 · (2680, 840) | Phao | Mặt 280 mm. Nâng theo mặt hoặc piston nổi 280 mm, chốt khi đứng yên. |
| 82 · (3030, 840) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| 61 · (2330, 530) | Cá sọc | Một đàn tuần tra 270 mm. Đánh dấu vùng, không đi vào hốc. Đủ 1,44 s trong vùng cắn thì thua. |
| 41 · (1630, 530) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| 21 · (930, 530) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 12 · (580, 840) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. Kiện B duy nhất, 12 là vị trí đầu và 74 là lần gặp lại. |
| 33 · (1280, 1150) | Phao | Mặt 280 mm. Nâng theo mặt hoặc piston nổi 280 mm, chốt khi đứng yên. |
| 54 · (1980, 1460) | Toa | Mặt 280 mm, trượt 330 mm trong 1,1 s. Bàn gọi ở cả hai đầu, không điều khiển bằng chạm. |
| 74 · (2680, 1460) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. Kiện B duy nhất, 12 là vị trí đầu và 74 là lần gặp lại. |
| 95 · (3380, 1770) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| b4 · (4080, 1460) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| d4 · (4780, 1460) | Rãnh | Rãnh 220 mm nhận nêm hoặc kiện đúng ID theo mạch. Đẩy chốt 32 mm. |
| f5 · (5480, 1770) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| h5 · (6180, 1770) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| j3 · (6880, 1150) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| k1 · (7230, 530) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C29`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +1101 XP lần đầu · +367 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 36 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 92–161 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | lặn 3.35 s · nhiệt 2.6 s · gặp cá 0.92 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Đưa kiện qua cửa khô không cần gọi lại. Lần 2 · Giữ cùng kiện và qua quạt cuối ngay nhịp nghỉ đã chọn. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 2 trường hợp tuyến và booster, 22 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Khôi phục đúng lúc thùng qua ranh giới. Không nhân đôi kiện, trừ hai thanh hoặc khóa chốt nếu chỉ đuôi qua.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn đổi môi trường, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C30. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
