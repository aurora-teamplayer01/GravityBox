# C33 · Crosswind

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 33/40 · ID lưu 33 · `COgheSlimeS133.unity` và `Room33.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-19eb67174b`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Kết hợp · Đổi cách ngắm sau khi quay đầu.** Một lượt đi dài và một lượt về. Qua M22, hướng bay đổi nhưng màu của cực vẫn giữ ý nghĩa vật lý.

Sau C32, yêu cầu level ≥ 3, E5 trở lên, tổng tập ≥ 230, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C34](../C34/README.md). Lần đầu +1938 XP, chơi lại +646 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C33 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **8660 × 2520 mm**, gốc dưới trái. Bệ 00 tại (264, 145), tâm thân cao hơn 47 mm. Lỗ ở tường trái (0, 2155). Đảo chiều tại M22. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M38 | 2043, 1840 | 202 | 526 | 80 |
| M39 | 1497, 1770 | 202 | 546 | -70 |
| M40 | 931, 1900 | 202 | 566 | 130 |
| M41 | 345, 2010 | 202 | 586 | 110 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Ghép đĩa M05 với M07, trượt cùng kiện M10. Mang chìa từ M16 qua chổi M18. Nếu mất dấu, dừng đến khi in lại rồi mở M20. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Quay đầu ở M22, đi xe M24. Đặt nêm M32 vào rãnh M35. Qua cực hút M38 rồi cực đẩy M40, hướng tới cửa bên trái. | Đủ 41 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở tường trái | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Không có ngã rẽ. Thử cung cao và cung thấp đến cùng bệ. Không được bỏ chốt.
- **Thử sai.** Chạm đúng lúc chổi M18 hạ xuống rồi bật sớm. Thử trở lại chổi để in lại trước khi mở khóa.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M31. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M41 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M08, M15, M22, M29, M36 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M05 in đĩa · M07 ổ đĩa · M14 bám có hạn · M16 in chìa · M18 chổi quét · M20 ổ khóa · M28 bám có hạn · M32 in nêm · M35 rãnh nêm | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M10 kiện hàng (+105, +0) · M24 xe trượt (-120, +0) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M09, M13, M21, M26, M30, M34, M39 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M19. Khiên M02 và nạp lại M25. Cờ M31. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M06, M17, M38 | Ghi trong vé chơi, tính thưởng lúc thắng |

Không có bể. Kiểm tra mặt kính và vạch bám có hạn.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 1168, 887 | 292 | +4.5 |
| M06 | 2255, 835 | 282 | -3.15 |
| M09 | 3349, 500 | 288 | -4.65 |
| M12 | 4556, 810 | 275 | +3.85 |
| M15 | 5666, 507 | 288 | -4.65 |
| M17 | 6423, 599 | 292 | +4.5 |
| M21 | 7898, 1317 | 292 | +4.5 |
| M25 | 7370, 2205 | 282 | -3.15 |
| M27 | 6619, 1703 | 275 | +3.85 |
| M30 | 5459, 1640 | 288 | -4.65 |
| M33 | 4271, 2182 | 292 | +4.5 |
| M36 | 3131, 1955 | 282 | -3.15 |
| M38 | 2284, 2102 | 292 | +4.5 |
| M40 | 1229, 1875 | 288 | -4.65 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 41 chốt, 1 lần đổi hướng, 14 chặng có cực, 0 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 7 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M39–M41 | Chưa đo người chơi |
| Vật lý | 2 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Kính, vòng cực và vệt bật. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Chạm đúng lúc chổi M18 hạ xuống rồi bật sớm. Thử trở lại chổi để in lại trước khi mở khóa. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=33`, `PET_QA=…/C33-bare-slow-controls-slime` và `…/C33-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C33 đạt 60,0 FPS trong 43,103 giây, P99 16,67 ms, dài nhất 16,67 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C34](../C34/README.md). Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 41 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
