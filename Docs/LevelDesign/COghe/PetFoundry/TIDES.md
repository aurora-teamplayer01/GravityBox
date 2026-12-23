# Pet Life · Đường bật cuối phòng và thủy triều

**22/12/2026 · C11–30** · [Bản chạy và kiểm tra](../../../Verification/COghePetLife/Boosters/README.md) · [Bố trí C11–20](../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) · [Bố trí C21–30](../../../../Studies/PetLife/Assets/Editor/FoundryLayout.cs)

P1 là chốt đầu tiên sau điểm xuất phát. Khoảng ngang đo từ tâm mặt đáp này đến tâm mặt đáp kế tiếp, tính bằng mm. Với toa di động, lấy vị trí rời toa sau khi chạy hết ray. Cú cuối qua cửa tính riêng.

## Lấy đà trước cửa

Ở C11–20, đoạn luyện nhảy xa nằm trước vách, toa hoặc cửa cuối. Chọn một nhịp dài hơn ở mỗi phòng, giữ nguyên những đoạn ngắn cần để lên toa và đổi hướng. Bảng tọa độ trong từng hồ sơ đã tính chiều phản chiếu.

| Phòng | Cú bật | Khoảng ngang | Phòng | Cú bật | Khoảng ngang |
|---|---|---:|---|---|---:|
| [C11](../PetFlood/C11/README.md) | P12 → P13 | 390 | [C16](../PetFlood/C16/README.md) | P19 → P20 | 415 |
| [C12](../PetFlood/C12/README.md) | P13 → P14 | 395 | [C17](../PetFlood/C17/README.md) | P19 → P20 | 420 |
| [C13](../PetFlood/C13/README.md) | P16 → P17 | 400 | [C18](../PetFlood/C18/README.md) | P19 → P20 | 425 |
| [C14](../PetFlood/C14/README.md) | P15 → P16 | 405 | [C19](../PetFlood/C19/README.md) | P20 → P21 | 430 |
| [C15](../PetFlood/C15/README.md) | P16 → P17 | 410 | [C20](../PetFlood/C20/README.md) | P19 → P20 | 434 |

Từ C21, bốn cú liên tiếp sau ngã rẽ đều ở trên mặt nước. Mỗi cú xa hơn cú trước 20 mm. Phòng kế tăng thêm 12 mm ở từng vị trí. Chiều rộng bệ vẫn là 206 mm. C30 có khoảng trống lớn nhất giữa hai mép bệ của đoạn này là 372 mm. Camera [nhìn trước về phía bệ](../../../../Studies/PetLife/Assets/World/GlassFollow.cs) và giữ nguyên góc khi kéo.

| Hồ sơ có tọa độ | Chốt | Bốn khoảng ngang | Rộng × cao (mm) |
|---|---|---|---|
| [C21](C21/README.md) | P23 → P27 | 410 · 430 · 450 · 470 | 5872 × 2900 |
| [C22](C22/README.md) | P24 → P28 | 422 · 442 · 462 · 482 | 6528 × 2950 |
| [C23](C23/README.md) | P25 → P29 | 434 · 454 · 474 · 494 | 6336 × 2450 |
| [C24](C24/README.md) | P26 → P30 | 446 · 466 · 486 · 506 | 6436 × 2810 |
| [C25](C25/README.md) | P28 → P32 | 458 · 478 · 498 · 518 | 6748 × 3050 |
| [C26](C26/README.md) | P29 → P33 | 470 · 490 · 510 · 530 | 7470 × 2580 |
| [C27](C27/README.md) | P30 → P34 | 482 · 502 · 522 · 542 | 7420 × 2880 |
| [C28](C28/README.md) | P31 → P35 | 494 · 514 · 534 · 554 | 7434 × 2600 |
| [C29](C29/README.md) | P32 → P36 | 506 · 526 · 546 · 566 | 8968 × 2610 |
| [C30](C30/README.md) | P34 → P38 | 518 · 538 · 558 · 578 | 9018 × 3320 |

Khi dựng, `ExtendFinish` giữ khoảng cách từ bệ cuối tới lỗ thoát. C21, C27 và C30 chạy sang trái nên phần mở rộng nằm ở mép trái. Các bệ trước đó, cả nhánh phụ, dời sang phải lần lượt 312, 660 và 808 mm trong hệ tọa độ mới. Dải nước C30 nằm từ x = 4308 đến 7358 mm. Sơ đồ PF1 và dữ liệu `rooms.json` lưu ý tưởng ban đầu. [Trình dựng hồ sơ](foundry.py) đọc các bệ cuối từ bảng Unity để ghi tọa độ hiện hành ở đầu mục 3.

## Dòng ngược và thời gian lặn

Mũi tên vàng viền sẫm trôi theo dòng ngược, mũi tên lam chỉ luồng hỗ trợ. Nước chỉ tác động lên phần thân đang chìm, không kéo tuột một cú ngắm đã bám. Lực giảm dần ở rìa vùng dòng. [Vật lý và đường ngắm](../../../../Studies/PetLife/Assets/TankChamber.cs) cùng đọc mặt nước, lực nổi, lực cản và gia tốc của luồng.

| Phòng | Cú đi ngược dòng | Gia tốc ngang cực đại, theo hướng nhìn (m/s²) | Đợt dâng theo thời gian | Lặn liên tục lâu nhất khi tắt trợ lực, chạy 30 Hz |
|---|---|---|---|---:|
| C16 | P5 → P6 | → 1,04 | Giữ ở 342 mm | 1,24 s |
| C17 | P2 → P3 | ← 1,15 | Giữ ở 395 mm | 1,47 s |
| C18 | P8 → P9 | → 1,27 | Sau P5, 374 → 500 mm trong 19 s | 1,36 s |
| C19 | P6 → P7 | ← 1,42 | Giữ ở 435 mm | 2,54 s |
| C20 | P6 → P7 | ← 1,49 | Van điều khiển phao cuối | 2,44 s |
| C23 | P18 → P19 | ← 1,72 | Sau P11, 442 → 577 mm trong 21 s | 2,20 s |
| C29 | P13 → P14 | → 1,90 | Sau P8, 460 → 620 mm trong 18 s | 2,19 s |
| C30 | P14 → P15, nhánh lặn | ← 2,12 | Sau P9, 730 → 890 mm trong 14 s | 1,88 s |

[Thủy triều](../../../../Studies/PetLife/Assets/BoostWater.cs) bắt đầu khi COghe chạm bệ an toàn, tiếp tục khi đứng chờ hoặc ngắm và dừng khi tạm ngưng mô phỏng. Hai mũi tên hướng lên bên mặt nước biến mất khi nước đạt đỉnh. Độ cao tính từ đáy bể. Thử lại đặt nước về mức đầu. Khi mở lại từ mốc lưu, bể theo thời gian được nạp từ mức đầu, còn C20 dựng lại theo những van đã mở.

Bình oxy giảm một nửa tốc độ hao khí. Ở sức bền tối thiểu, khoảng lặn liên tục tăng từ 5 lên 10 giây. Nổi lên hoặc vào vòm khí sẽ hồi đầy. C23 thêm vòm ở P17 và P20, C29 ở P11 và P15, C30 ở P16 của nhánh lặn. Nhánh máy in C30 vẫn ở trên đỉnh nước. Dòng chảy, nhịp dâng và khoảng cách không đổi khi bỏ qua trợ lực.

## Kiểm tra

Trên bản Mac đầu tiên của đợt này, cả 20 phòng C11–30 đã qua bài kéo thả 60 Hz có sao và 30 Hz tắt nhặt. Cột lặn lấy từ `TANK_TIME deepest` của tuyến chính 30 Hz, gồm thời gian nghỉ ở bệ ngập ngoài vòm. Ở 40 cú cuối giữa các bệ C21–30, lần kéo lớn nhất trong nhật ký 30 Hz là 79,2% thang kéo chuẩn. Mốc 100% cho vận tốc 3,4 m/s trước tác động của ký sinh. Các lượt kiểm tra dùng hồ sơ tạm, giữ nguyên số chốt, thử Retry và yêu cầu cả 32 hạt thoát.

Để thử riêng lúc nước đầy, chạy `PET_QA` có hậu tố `tide-bare-slow-controls-slime` với `PET_ROOM` là 18, 23, 29 hoặc 30. [Bộ lái thử](../../../../Studies/PetLife/Assets/World/SlimePilot.cs) đứng ở vòm đầu đợt dâng, đợi tới đỉnh và ghi `PET_HIGH_TIDE` trước khi bật tiếp.

| Lượt chờ nước đầy, 30 Hz, tắt nhặt | Độ sâu khi rời vòm | Khí còn lại | Lặn liên tục lâu nhất | Số cú tới khi thoát |
|---|---:|---:|---:|---:|
| C18 | 500 mm | 100% | 1,28 s | 23 |
| C23 | 577 mm | 100% | 2,21 s | 30 |
| C29 | 620 mm | 100% | 2,20 s | 39 |
| C30 | 890 mm | 100% | 1,98 s | 39 |

Cả bốn lượt đều thoát đủ 32 hạt, không cần tự cứu. Ở C29, hai cú đầu từ P8 rơi lại vào vòm. Cú thứ ba từ mép vòm đưa thân xuống P9. Tần số mô phỏng trên Mac chưa cho biết tốc độ trên điện thoại hoặc mức độ dễ ngắm của người chơi mới.

**Sửa riêng C23** · Lượt thử nhánh phao ban đầu hụt P21 rồi kẹt ở mặt kiện bên dưới. Khoảng trống trên hai bệ phụ chỉ còn 138 và 134 mm. Nâng dãy P5–9 để chừa 438 và 394 mm, giữ nguyên độ cao hai bệ phao và giới hạn nước. [Hồ sơ C23](C23/README.md) ghi vị trí mới. Sau sửa, cả hai nhánh đều qua ở 60 Hz có sao và 30 Hz tắt trợ lực sau khi đợi nước đầy. Thử thêm tuyến chính 30 Hz tắt trợ lực khi nước đang dâng. Cả năm lượt cần 30 cú mỗi lượt và không dùng cứu hộ.
