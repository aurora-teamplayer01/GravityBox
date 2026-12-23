# C36 · Tidal Pull

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 36/40 · ID lưu 36 · `COgheSlimeS136.unity` và `Room36.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-bc7ca1d135`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Giới thiệu · Cảm nhận lực hút qua mặt nước.** M05 khởi động bể. Nhìn đường ngắm ngắn đi khi COghe lặn, trong khi cực vẫn đổi hướng bay. Dùng M08 và M11 để chia quãng nín thở.

Sau C35, yêu cầu level ≥ 3, E6 trở lên, tổng tập ≥ 390, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C37](../C37/README.md). Lần đầu +2952 XP, chơi lại +984 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C36 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **6132 × 3780 mm**, gốc dưới trái. Bệ 00 tại (258, 640), tâm thân cao hơn 47 mm. Lỗ ở tường phải (6132, 3385). Đảo chiều tại M16, M31. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M41 | 4053, 2960 | 196 | 538 | -120 |
| M42 | 4611, 3010 | 196 | 558 | 50 |
| M43 | 5189, 3160 | 196 | 578 | 150 |
| M44 | 5787, 3270 | 196 | 598 | 110 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Từ M07 vượt dòng ngược, dừng tại M08. Vượt vùng cá M09, hít thở ở M11 rồi thoát qua phao M12. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Đưa chìa M18 tới M21. Rời xe M25 khi đã ổn định, lên thang M30 rồi ghép đĩa M37 đến M39. | Đủ 44 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở tường phải | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Không có ngã rẽ. Thử cung cao và cung thấp đến cùng bệ. Không được bỏ chốt.
- **Thử sai.** So sánh đường ngắm lúc bể thấp và đầy ở M07. Hết hơi rồi thử lại, kiểm tra nước và đồng hồ được đặt lại.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M33. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên, cạn khí hoặc bị cá bắt. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M44 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M05, M08, M11, M13, M17, M23, M29, M35, M40 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M03 bật mạch · M12 phao nổi · M15 bám có hạn · M18 in chìa · M21 ổ khóa · M34 bám có hạn · M37 in đĩa · M39 ổ đĩa | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M12 phao nổi (+0, +115) · M25 xe trượt (-118, +0) · M30 thang nâng (+0, +103) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M14, M16, M22, M24, M28, M32, M38, M42 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M20. Khiên M02 và nạp lại M26. Cờ M33. Ad Lab đặt bình khí tại M01, bản thường đặt trên cung đầu. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M07, M19, M41 | Ghi trong vé chơi, tính thưởng lúc thắng |

Bể từ x = 1893 đến 4558 mm. Sau M05, mực nước từ 456 lên 646 mm trong 19 s. Dòng ngược khi rời M07 đạt 1.78 m/s². Túi khí tại M05, M08, M11. Vùng cá trước M09.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 1170, 1189 | 292 | +4.5 |
| M06 | 2220, 687 | 232 | +3.6 |
| M08 | 2878, 154 | 225 | -3.4 |
| M11 | 3895, 494 | 232 | +3.6 |
| M14 | 4955, 805 | 288 | -4.65 |
| M18 | 5315, 1673 | 275 | +3.85 |
| M20 | 4526, 2118 | 279 | +4.1 |
| M20 | 4588, 1820 | 268 | -3.45 |
| M23 | 3466, 1715 | 282 | -3.15 |
| M26 | 2225, 1892 | 292 | +4.5 |
| M28 | 1512, 1948 | 275 | +3.85 |
| M31 | 388, 2888 | 292 | +4.5 |
| M34 | 1122, 3175 | 288 | -4.65 |
| M36 | 1884, 3340 | 282 | -3.15 |
| M38 | 2649, 3158 | 279 | +4.1 |
| M38 | 2587, 2860 | 268 | -3.45 |
| M41 | 3769, 3060 | 288 | -4.65 |
| M43 | 4922, 3387 | 292 | +4.5 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 44 chốt, 2 lần đổi hướng, 16 chặng có cực, 2 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 8 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M42–M44 | Chưa đo người chơi |
| Vật lý | 3 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Nước, cá, lực cản và cực tại vùng lặn. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | So sánh đường ngắm lúc bể thấp và đầy ở M07. Hết hơi rồi thử lại, kiểm tra nước và đồng hồ được đặt lại. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=36`, `PET_QA=…/C36-bare-slow-controls-slime` và `…/C36-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C36 đạt 59,97 FPS trong 46,57 giây, P99 16,67 ms, dài nhất 33,34 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C37](../C37/README.md). Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 44 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
