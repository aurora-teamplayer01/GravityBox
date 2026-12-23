# C35 · Split Field

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 35/40 · ID lưu 35 · `COgheSlimeS135.unity` và `Room35.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-e967c9ad4a`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Kết hợp · Chọn dấu trên đường đi xuống.** Đáp M05 ở cao độ khác để thay cặp khuôn và ổ. Tới M10 quan sát hai vòng trái dấu cùng tác động lên một lần bay.

Sau C34, yêu cầu level ≥ 3, E5 trở lên, tổng tập ≥ 230, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C36](../C36/README.md) khi đạt E6 và 390 điểm tập. Lần đầu +2565 XP, chơi lại +855 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C35 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **6590 × 4020 mm**, gốc dưới trái. Bệ 00 tại (6019, 3130), tâm thân cao hơn 47 mm. Lỗ ở đáy (141, 0). Đảo chiều tại M15, M30. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M40 | 2172, 380 | 196 | 534 | -85 |
| M41 | 1618, 290 | 196 | 554 | -90 |
| M42 | 1044, 205 | 196 | 574 | -85 |
| M43 | 450, 180 | 196 | 594 | -25 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Theo nhánh chìa M05 đến ổ M08. Qua xe M16 và cặp cực M20. In nêm M21, qua chổi M23, ghép rãnh M25. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Đi qua kiện M34, răng M38 và cặp cực M39. Sau chốt cuối, lựa hướng chui xuống đáy thay vì tiếp tục bật ngang. | Đủ 43 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở đáy | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Chọn đường phụ từ M05b đến M08b. In đĩa → Bệ thường → Bệ thường → Ổ đĩa. Trở lại M04 để đổi nhánh trước khi nhập lại tại M09.
- **Thử sai.** Từ nhánh chìa, thử chuyển sang ổ đĩa ngay M08. Sau đó về M04, chọn lại cả nhánh đĩa, kiểm tra sao và trợ lực chỉ ghi một lần.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M33. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M43 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M10, M15, M20, M27, M32, M39 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M05 in chìa · M06 công tắc · M07 công tắc · M08 ổ khóa · M12 bám có hạn · M21 in nêm · M23 chổi quét · M25 rãnh nêm · M28 bám có hạn · M38 răng chắn | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M16 xe trượt (+90, +0) · M34 kiện hàng (-118, +0) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M09, M13, M18, M24, M29, M31, M36, M41 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M19. Khiên M02 và nạp lại M26. Cờ M33. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M11, M22, M40 | Ghi trong vé chơi, tính thưởng lúc thắng |

Không có bể. Kiểm tra mặt kính và vạch bám có hạn.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 5141, 3190 | 288 | -4.65 |
| M10 | 2507, 3503 | 279 | +4.1 |
| M10 | 2569, 3205 | 268 | -3.45 |
| M12 | 1816, 3228 | 275 | +3.85 |
| M14 | 1077, 3175 | 282 | -3.15 |
| M18 | 1553, 2292 | 292 | +4.5 |
| M20 | 2236, 2209 | 274 | -3.45 |
| M20 | 2302, 1919 | 262 | +3.55 |
| M22 | 2984, 2050 | 288 | -4.65 |
| M26 | 4530, 2458 | 279 | +4.1 |
| M26 | 4468, 2160 | 268 | -3.45 |
| M29 | 5578, 2035 | 282 | -3.15 |
| M32 | 5611, 1020 | 275 | +3.85 |
| M35 | 4334, 800 | 279 | +4.1 |
| M35 | 4396, 502 | 268 | -3.45 |
| M37 | 3611, 962 | 292 | +4.5 |
| M39 | 2941, 846 | 274 | -3.45 |
| M39 | 2875, 556 | 262 | +3.55 |
| M42 | 1346, 287 | 288 | -4.65 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 43 chốt, 2 lần đổi hướng, 14 chặng có cực, 5 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 8 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M41–M43 | Chưa đo người chơi |
| Vật lý | 2 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Hai cực chồng vùng, kính và vệt bật. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Từ nhánh chìa, thử chuyển sang ổ đĩa ngay M08. Sau đó về M04, chọn lại cả nhánh đĩa, kiểm tra sao và trợ lực chỉ ghi một lần. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=35`, `PET_QA=…/C35-bare-slow-controls-slime` và `…/C35-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C35 đạt 60,0 FPS trong 46,603 giây, P99 16,67 ms, dài nhất 16,68 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C36](../C36/README.md) khi đạt E6 và 390 điểm tập. Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 43 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
