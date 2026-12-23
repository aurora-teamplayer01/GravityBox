# C34 · Coil Tower

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 34/40 · ID lưu 34 · `COgheSlimeS134.unity` và `Room34.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-8ad4d4bca5`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Luyện tập · Canh điểm xuất phát sau khi bệ nâng.** Thang M09, M20, M31 đưa COghe qua ba lần đổi tầng. Thử ngắm trước và sau khi thang đứng yên để thấy điểm xuất phát dịch chuyển.

Sau C33, yêu cầu level ≥ 3, E5 trở lên, tổng tập ≥ 230, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C35](../C35/README.md). Lần đầu +2229 XP, chơi lại +743 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C34 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **5356 × 4900 mm**, gốc dưới trái. Bệ 00 tại (1031, 150), tâm thân cao hơn 47 mm. Lỗ ở trần (198, 4900). Đảo chiều tại M10, M21, M32. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M39 | 2160, 4300 | 196 | 530 | -70 |
| M40 | 1610, 4390 | 196 | 550 | 90 |
| M41 | 1040, 4470 | 196 | 570 | 80 |
| M42 | 450, 4550 | 196 | 590 | 80 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Sau xe M06 và thang M09, đi ngược về phía ổ M16 với chìa M13. Quan sát cực trên đường tới thang M20. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Lướt theo kiện M27, đi thang M31 rồi đổi hướng lần cuối. Qua vạch bám M36 và laser M40 trước khi bật lên trần. | Đủ 42 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở trần | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Không có ngã rẽ. Thử cung cao và cung thấp đến cùng bệ. Không được bỏ chốt.
- **Thử sai.** Tạm dừng giữa hành trình M20. Sau khi tiếp tục, kiểm tra bệ và chỉ báo chạm còn trùng nhau.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M32. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M42 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M07, M11, M17, M22, M28, M34, M38 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M03 bật mạch · M13 in chìa · M16 ổ khóa · M23 bám có hạn · M36 bám có hạn | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M06 xe trượt (+95, +0) · M09 thang nâng (+0, +115) · M20 thang nâng (+0, +105) · M27 kiện hàng (+104, +0) · M31 thang nâng (+0, +126) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M08, M12, M15, M21, M26, M30, M35, M40 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M19. Khiên M02 và nạp lại M25. Cờ M32. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M05, M18, M39 | Ghi trong vé chơi, tính thưởng lúc thắng |

Không có bể. Kiểm tra mặt kính và vạch bám có hạn.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 1975, 722 | 292 | +4.5 |
| M05 | 2677, 730 | 282 | -3.15 |
| M08 | 3858, 540 | 288 | -4.65 |
| M11 | 4604, 1452 | 292 | +4.5 |
| M14 | 3538, 1558 | 275 | +3.85 |
| M17 | 2428, 1525 | 288 | -4.65 |
| M20 | 1304, 2192 | 292 | +4.5 |
| M23 | 1288, 2590 | 288 | -4.65 |
| M26 | 2407, 2755 | 282 | -3.15 |
| M29 | 3597, 2800 | 288 | -4.65 |
| M32 | 4747, 3730 | 292 | +4.5 |
| M35 | 3997, 4040 | 288 | -4.65 |
| M37 | 3248, 4575 | 282 | -3.15 |
| M39 | 2403, 4637 | 292 | +4.5 |
| M41 | 1340, 4470 | 288 | -4.65 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 42 chốt, 3 lần đổi hướng, 15 chặng có cực, 0 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 8 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M40–M42 | Chưa đo người chơi |
| Vật lý | 5 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Kính, vòng cực và vệt bật. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Tạm dừng giữa hành trình M20. Sau khi tiếp tục, kiểm tra bệ và chỉ báo chạm còn trùng nhau. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=34`, `PET_QA=…/C34-bare-slow-controls-slime` và `…/C34-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C34 đạt 60,0 FPS trong 45,053 giây, P99 16,67 ms, dài nhất 16,69 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C35](../C35/README.md). Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 42 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
