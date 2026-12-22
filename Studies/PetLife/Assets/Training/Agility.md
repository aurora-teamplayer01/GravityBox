# COghe Pet Life · Năm trò phản xạ Linh hoạt

Hồ sơ chung v2 · 21/12/2026 · Pet Life. [Đã kiểm chứng bằng Unity trên Mac](../../../../Docs/Verification/COghePetLife/MiniPhysics/README.md). Cần chơi tay trên điện thoại.

## 1. Phạm vi

Theo [mẫu thiết kế](../../../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md) và [phác thảo năm trò](../../../../PLANS/pet-life/campaign-review/README.md). Bấm **Train** để mở **Mini games**, vuốt danh sách và chọn thẻ trò chơi có nhãn Agility. Mỗi hàng bên dưới là một mã game ổn định. Hạng lưu từ 0 đến 3, hiển thị từ 1 đến 4 trên màn chọn. [Candy Vault](../Arcade/CandyVault.cs) có thẻ riêng trong cùng danh sách. Các phòng kính thuộc Campaign.

## 2. Mục tiêu và tiến trình

Nhìn động tác của COghe để đoán lúc ra tay. Mỗi trò dạy một cử chỉ. Bốn hạng cần lần lượt **3, 5, 7, 9** pha thành công. Hạng sau cần qua hạng trước của cùng trò và đạt tối thiểu E2, E3, E4 tương ứng. Mốc mở riêng của trò vẫn áp dụng.

## 3. Bố trí, thao tác và cách giải

Khung dọc 390 × 844, camera cố định. Bắt đầu chạm trong dải y = 134–724, chừa bảng điểm phía trên và hướng dẫn phía dưới. Dùng một ngón. Đây là các bài phản xạ trong phòng lab, không có xoay hộp, tách hạt hay lỗ thoát.

| ID · mở | Thao tác và dấu hiệu thành công | Hạng 2 → 3 → 4 | Lỗi dễ gặp và cách sửa |
|---|---|---|---|
| 0 · E1 · [Achoo!](../Arcade/Achoo.cs) | Giữ để ép dẹt COghe dưới robot. Khi đèn xanh, nhả để bật lên lấy bánh | Giữ qua hai luồng → nhả trong khoảng trống giữa hai luồng → giữ qua hai luồng rồi bật trước luồng thứ ba | Nhả sớm hoặc muộn làm bé dính kính. Đợi bé tự bóc ra rồi giữ lại |
| 1 · E1 · [Snack Snap](../Arcade/SnackSnap.cs) | Nhìn món mẫu ở trên. Chạm trực tiếp món bay khi vào cung sáng để bé phóng lưỡi | Đổi bên → đợi đồ ăn nảy khỏi khay → chọn đúng món giữa hai món cùng sáng | Chạm sai món hoặc ngoài tầm thì lưỡi rụt lại. Đợi lượt bay kế |
| 2 · E2 · [Tentacle Beat](../Arcade/TentacleBeat.cs) | Nhìn xúc tu vươn tới đích. Khi vòng sáng khép, vuốt trái, lên hoặc phải ít nhất 26 đơn vị | Đổi trái phải → nghỉ theo dấu tạm dừng → thêm trống thấp, vuốt xuống giữa nhịp ngắn | Sai hướng hoặc lệch nhịp hiện dấu ×. Theo lại cùng mũi tên |
| 3 · E3 · [Jelly Juggle](../Arcade/JellyJuggle.cs) | Rê ngang đưa COghe đến dấu vàng dưới đường bóng rơi. Đỡ bằng đầu cho bóng bật lên | Bóng bật khỏi vách sáng → xen kẽ bóng cao và thấp, rơi thẳng và bật vách → đỡ lệch tâm để đường chấm chạm chuông | Rơi bóng thì đặt tay lại. Hạng cuối cần chỉnh cả điểm chạm lẫn hướng nảy |
| 4 · E4 · [Freeze Flash](../Arcade/FreezeFlash.cs) | Chờ đèn máy ảnh chuyển xanh, chạm để giữ tư thế cho tới lúc chụp | Chụp liên tiếp → chọn đúng nút trái, giữa hoặc phải khớp với máy ảnh → máy lia đổi hướng và đổi nhịp | Chạm quá sớm thì chạm lần nữa để nhảy tiếp. Mỗi ảnh cần tạo dáng lại |

### Chuyển động và nhịp tăng khó

- **Achoo!** Độ nén còn lại lúc thả quyết định vận tốc bật lên. Cùng trọng lực, đỉnh quỹ đạo cao hơn khi căn gần đầu khoảng nhả. Từ hạng 1 tới hạng 4, khoảng nhả lần lượt dài 1,62 s, 1,18 s, 0,88 s và 0,58 hoặc 0,72 s theo độ cao luồng. Hạng 4 yêu cầu giữ một lần qua hai luồng, nhả trước luồng ba.
- **Snack Snap.** Món ăn bay theo đường ném xiên. Từ hạng 3, món chính rơi xuống khay ở vị trí thay đổi, vận tốc thẳng đứng đổi dấu và còn một nửa sau va chạm. Chờ sau khi khay nảy mới bắt được. Món tiếp tục chuyển động tới lúc chạm lưỡi. Hạng 4 có cả món mồi sáng để buộc người chơi đối chiếu với món mẫu.
- **Tentacle Beat.** Mặt trống lún và hồi dần sau cú đánh đúng. Đường dẫn thao tác vẫn rõ khi tắt âm. Cửa sổ đúng nhịp thu hẹp từ ±0,54 s đến ±0,321 s, hạng cuối bổ sung hướng thứ tư, giữ nguyên thao tác vuốt.
- **Jelly Juggle.** Cùng gia tốc rơi khi bóng rơi và khi bật lên. COghe có gia tốc ngang và quãng phanh. Hệ thống lấy vị trí đầu tại thời điểm bóng chạm. Giữa hai lần đỡ, bóng giữ vận tốc ngang qua đỉnh quỹ đạo. Điểm đánh đầu lệch tâm ảnh hưởng điểm rơi. Chỉ va vào vách hoặc chuông mới làm bóng đổi hướng trên không. Khi trượt, bóng rơi, nảy thấp rồi lăn. Chỉ trúng chuông nếu quỹ đạo bật thực nằm trong vùng đích ở đỉnh, đường chấm dùng cùng điểm dự báo. Ngắm vào dấu vàng rồi tinh chỉnh ngang cho chuông đổi sang xanh.
- **Freeze Flash.** Chạm để giữ nét mặt, cơ thể vẫn đáp đất theo đà nhảy. Từ hạng 3 chọn cột khớp với vị trí máy ảnh. Chọn nhầm có thể sửa trước khi màn trập đóng. Ở hạng 4, máy luôn dừng trước khi hiện tín hiệu, kể cả lúc đổi hướng. Chế độ giảm chuyển động giữ thời hạn và điểm đích, bỏ chuyển động lia.

## 4. Thắng và phục hồi

Sai một pha mất chuỗi, giữ số pha thành công. Đủ mục tiêu thì chốt lượt, chuyển sang chọn điểm phụ rồi nhận thưởng. Mở bài chưa trừ phí. Lệnh bắt đầu hợp lệ trừ 6 năng lượng, 4 No và tối đa 3 Sạch. Tạm dừng hủy thao tác đang giữ. Restart đặt lại bài và dùng lại mã lượt đã trả phí. Rời bài kết thúc lượt.

## 5. Cơ chế dùng chung

[AgilityArcades](../Arcade/AgilityArcades.cs) tạo trò từ mã, seed và hạng. [PetArcade](../Arcade/PetArcade.cs) kiểm tra phí qua `StartMove`. `Step` xử lý cử chỉ và kết quả, `Paint` vẽ tín hiệu. Bài thử trên máy tính cấp đầu vào qua `Demo`, không sửa vị trí hay kết quả. Món ăn trong bài chỉ là đạo cụ.

## 6. Hình ảnh và âm thanh

COghe trong phòng lab co giãn, nghiêng và nhìn theo mục tiêu. Quầng sáng, mũi tên, đường chấm và nhịp thu vòng vẫn truyền đạt thời điểm khi tắt tiếng. [Âm thanh](../Arcade/LifeArcadeAudio.cs) phân biệt bắt đầu, trúng, hụt và chuỗi tốt. Giảm chuyển động giữ nguyên cửa sổ thao tác. Ảnh của Freeze Flash chỉ xuất hiện trong lượt.

## 7. Độ khó và chi phí

Các hạng giữ 3, 5, 7, 9 pha trúng. Hạng sau thêm quyết định hoặc rút ngắn thời gian phản ứng. Màn chọn hiển thị mục tiêu riêng cho từng hạng. Thời lượng trung bình dưới đây tính bằng giây mô phỏng với cùng bộ thao tác mẫu ở 32 biến thể và 6 nhịp. Cần kiểm tra thêm với người chơi thật để đánh giá cảm giác khó.

| Trò | 1 | 2 | 3 | 4 |
| --- | ---: | ---: | ---: | ---: |
| Achoo! | 9,88 | 19,29 | 22,11 | 31,08 |
| Snack Snap | 5,69 | 8,38 | 12,40 | 15,13 |
| Tentacle Beat | 5,22 | 7,75 | 11,64 | 13,37 |
| Jelly Juggle | 5,37 | 8,92 | 12,21 | 15,68 |
| Freeze Flash | 9,11 | 11,56 | 15,70 | 18,63 |

Bài kiểm tra giao diện giữ giới hạn dưới 64.000 đỉnh cho lớp UI. Giới hạn này không đánh giá tải toàn khung hình.

## 8. Kết quả trên máy tính

- Ngày 21/12/2026, chạy riêng năm trò bằng Mono và UnityEngine.CoreModule, thay hàm vẽ bằng hàm rỗng. Qua 3.840 lượt gồm 5 trò × 4 hạng × 32 biến thể × 6 nhịp (13, 15, 30, 60, 90 và 120 Hz). Thời lượng lượt mẫu ngắn nhất của mỗi hạng sau đều lớn hơn lượt dài nhất của hạng liền trước trong cùng trò.
- Ở 30, 60 và 120 Hz, lấy 3.115 mẫu giữa các va chạm tại hạng cuối Jelly Juggle. Sai số lớn nhất của gia tốc dọc suy từ vị trí là 1,367 trên 650 đơn vị giao diện/giây². Bóng bật khỏi vách 18 lần trong ba lượt. Tỷ lệ độ lớn vận tốc dọc ngay sau và ngay trước lần nảy đầu của Snack Snap xấp xỉ 0,4993 trên mục tiêu 0,5.
- Cả 30 ca cố tình thao tác sai ở hạng cuối rồi chơi lại đều hoàn thành với đúng một lần trả phí. Thêm 1.280 lượt chạm ngẫu nhiên, hủy thao tác, chơi tiếp và thử chạm lại sau khi thắng ở cả hai chế độ chuyển động. Kiểm tra hành vi đầu vào và tính điểm, chưa mô phỏng ngắt ứng dụng bởi hệ điều hành trong bộ Mono.
- Chạy `bash Tools/Tests/PetPlayer.sh agility` và `bash Tools/Tests/PetPlayer.sh agility-tablet` sau khi dựng macOS. [Bộ thử](../Arcade/LifeAgilityProof.cs) ghi `PET_REFLEX_LIMITS` cho từng hạng, kiểm tra sai rồi phục hồi ở 30 và 60 Hz. `PET_AGILITY_PASS` xác nhận 20 bài qua luồng UI, gồm kiểm tra mở khóa, từ chối phí, thử lại, phát âm và nhận thưởng một lần.

## 9. Còn phải thử trên điện thoại

Chưa đo iPhone hoặc OPPO. So E0 trong chế độ thử với E3 và E9 khi có bài phù hợp. Kiểm tra gốc lưỡi khi mặt co giãn, tay mực che mắt, bóng sát mép, chạm nhanh khi tắt âm, rung khi chuyển nền và cử chỉ sát vùng an toàn. Đo thời gian khung p50/p95/p99, CPU, GPU, GC và nhiệt sau nhiều lượt trên cùng máy.

## 10. Lưu và nghiệm thu

[Hồ sơ v10](../Model/PetArchive.cs) lưu số lần qua và kỷ lục tại `game × 4 + hạng`. [Mô hình](../Model/PetLifeModel.cs) tách kỷ lục khỏi điểm Linh hoạt và tiến độ Campaign. Giữ nguyên mã cũ khi thêm trò. Còn thử tắt ứng dụng tại bước nhận thưởng và đánh giá độ dễ hiểu bằng chơi tay trên thiết bị thật.
