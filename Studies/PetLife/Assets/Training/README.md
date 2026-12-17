# COghe Pet Life • Các bài tập trong phòng

## 1. Phạm vi

Bản thử ngày 16/12/2026. [Mục 3 của GDD](../../../../PLANS/COGHE_PET_LIFE_GDD.md) quy định cách tính lượt, mốc mở và phần thưởng. [Ảnh trong game từng bài](../../../../Docs/Verification/COghePetLife/Training/review.html). Hồ sơ chung dưới đây theo [mẫu level](../../../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md) cho 31 bài dùng chung luồng vào bài trong [LifeTrain](../LifeTrain.cs). Mỗi cặp số trong bảng là mã môn và bài trong lưu trữ, bắt đầu từ 0. Bảy bài kéo Slime mang mã 1/0 đến 1/6 chạy scene riêng.

**Kịch bản mở đầu.** [First Contact](../../../../Docs/Verification/COghePetLife/FirstContact/review.html) dùng chính ba phòng S1, S5 và S6. Trong phần hướng dẫn, mỗi lần thoát đủ 32 hạt trừ 7 No, 1 Sạch và 4 Năng lượng. Không có sao bắt buộc hoặc chọn điểm phụ. Sau S6 là cảnh thử kéo trên S13. Mức No 24 chặn điều khiển trước khi tính phí. Chăm đúng ba bước và đạt Lv3 để chơi S13 thật. Ba phòng đầu đã có dấu hoàn thành, có thể chơi lại ở hạng 2. S13 vẫn yêu cầu S5 và S6. Mọi phòng giữ vật lý, lối ra và hình học cũ.

**Hai kỳ đầu.** Ô Train mở sau phần chăm đầu cho hồ sơ mới. Tên bài gợi ý mở thẳng một bài cơ bản. Chỉ lần nhập đúng thao tác bắt đầu mới tốn năng lượng. Với Twin Cores, Narrow Passage, Bent Ink và Long Pulses, điều kiện Lv6 trong bảng giảm xuống Lv3 sau E2, vẫn cần qua bài đầu cùng môn. Hạng từng bài giữ nguyên khi lột xác.

### Buồng kính và phản ứng trong bài tập

Cả bảy bản sao do [LifeBuild](../Editor/LifeBuild.cs) tạo dùng phòng thí nghiệm. [GlassHouse](../World/GlassHouse.cs) đọc kích thước từ khung, bệ, lớp trượt, gió và lỗ thoát thật. [GlassGuide](../World/GlassGuide.cs) lấy đường dự đoán từ bộ điều khiển Slime. Kính trong cho bám, tím cho trượt, lưới xanh lá cho nảy, xanh lam chỉ gió. Dùng biểu tượng và hướng chuyển động để phân biệt cả khi không nhận ra màu. Cảnh Slime nguồn không đổi.

[LifeMotion](../LifeMotion.cs) phản ứng với hướng bật, trạng thái bay, lần bám và nhịp đặt lại của cả bảy phòng. 24 bài trong bảng dùng [PetExerciseActing](PetExerciseActing.cs) để đọc trạng thái hiện tại và [LifeExerciseActing](../LifeExerciseActing.cs) để điều khiển biểu cảm. Trạng thái chạm, phần thưởng và 32 hạt va chạm do gameplay quản lý. [Kết quả kiểm tra](../../../../Docs/Verification/COghePetLife/Lab/GlassHouse.txt) có cả nhảy hụt, thử lại và nhận thưởng.

## 2. Mục tiêu và thứ tự

| ID | Tên | Mốc | Luật mới, thao tác qua bài và cách sửa |
| --- | --- | --- | --- |
| 0/0 | Core Push | 2 | Dồn vai, nhả trong dải bạc hà ba lần. Hụt giữ nguyên khấc. |
| 0/1 | Twin Cores | 6 | Đổi vai theo đèn. Nhầm vai, thử lại đúng bên. |
| 0/2 | Counterweight | 11 | Tự chọn vai có ngưỡng hợp tay. Có thể đổi sau khi hụt. |
| 0/3 | Switch Press | 17 | Đổi vai và độ nén theo tải qua bốn trạm. |
| 0/4 | Lab Freight | 25 | Giữ ngọc trong dải trượt để nâng ba kiện. Lệch ngắn được chỉnh lại. |
| 0/5 | Mold & Move | 34 | Nặn khối rồi đẩy, lặp hai cặp. Xoá nét không mất chặng cũ. |
| 0/6 | Vault Run | 44 | Xen kẽ nén nhanh và giữ cân bằng dài hơn. |
| 1/0 | Glass House · S1 | 3 sau hướng dẫn, 2 với hồ sơ cũ | Kéo ngược, thả để phóng vào cổng sáng. |
| 1/1 | Narrow Passage · S5 | 3 sau hướng dẫn, 6 với hồ sơ cũ | Đưa thân mềm qua khe dưới, bám lại rồi bật lên. |
| 1/2 | Spring Room · S6 | 3 sau hướng dẫn, 9 với hồ sơ cũ | Dùng đệm xanh đổi hướng, tránh trượt khỏi đường ra. |
| 1/3 | Bank & Slide · S13 | 3 sau hướng dẫn, 11 với hồ sơ cũ | Lấy đà vào đệm xanh rồi trượt dưới mép chắn. |
| 1/4 | Glass Well · S4 | 14 | Nhảy nối tiếp trên kính trống, tránh các dải tím. |
| 1/5 | Tailwind · S11 | 17 | Để gió ngang đưa qua lối hẹp, chỉnh lại từ sàn. |
| 1/6 | Updraft · S18 | 25 | Tìm gió từ bên phải, bật theo đệm vào hốc cao. |
| 1/7 | Drift Pads | 25 | Kéo ngang, đón giữa ba bệ chuyển động. Mép tím trượt xuống, thử lại. |
| 1/8 | Star Catch | 34 | Đón bệ và ôm sao vượt gờ luân phiên. |
| 1/9 | Slipstream | 44 | Bệ lướt nhanh, vùng bám hẹp hơn qua năm trạm. |
| 2/0 | Shadow Print | 2 | Lấp ba khuôn sáng. Chạm lại ô thừa hoặc xoay khối. |
| 2/1 | Bent Ink | 6 | Nối các nhánh gấp khúc. Thu hồi từ ngọn. |
| 2/2 | Mirror Gate | 11 | Dáng gốc và hình phản chiếu đều được. |
| 2/3 | Echo Walls | 17 | Nặn lại cùng cơ thể qua hai cặp cổng, được xoá nét. |
| 2/4 | Living Bridge | 25 | Nối cầu từ trái sang phải theo ô sáng để đưa ngọc về rổ. |
| 2/5 | Shape & Leap | 34 | In đệm rồi nhún tới bệ, lặp hai lần. |
| 2/6 | Ink Circuit | 44 | Luân phiên khuôn và cầu, giữ liên thông. |
| 3/0 | Star Shuttle | 2 | Giữ để ôm, nhả khi sao vào dải sáng, nghỉ khi bay. |
| 3/1 | Long Pulses | 6 | Đổi nhịp dài và ngắn theo gờ. |
| 3/2 | Pulse Shift | 11 | Chọn sóng ngắn hay dài mỗi trạm. |
| 3/3 | Twin Stars | 17 | Hai nhịp một trạm, chờ chạm nền để ôm ngôi tiếp theo. |
| 3/4 | Ring Swing | 25 | Giữ cho đu, nhả khi nằm trên nôi. Có thể đợi lần đu về. |
| 3/5 | Star Press | 34 | Chở qua gờ và mở chốt bằng lực vai. |
| 3/6 | Pulse Relay | 44 | Qua sóng đôi rồi đu vòng tốc độ cao, năm chặng. |

## 3. Bố cục và thao tác

Khung nhìn chính diện giữ cố định. Hệ toạ độ dọc 390 × 844 trong vùng an toàn. Hàng điều hướng chiếm 90 đơn vị trên cùng. Đèn trạm ở y112, gợi ý ở y165, mặt chơi ở y205–670, dòng trợ giúp ở y709. Đầu vào không xoay hộp. Camera và hướng xoay thú không thay đổi phán định.

- Vai trái và phải nằm ở x25–190 và 200–365, y589–672. Nhả ngoài nút vẫn thực hiện lệnh. Chở kiện dùng trục ngang.
- Khuôn 5 × 5 từ x65, y234, bước 52. Neo giữa ô 12 hoặc ô 10 khi nối cầu. Chạm ô kề hoặc kéo xuyên nhiều ô theo hàng và cột. Không nối chéo. Không cho xoá một ô nếu phần còn lại rời neo.
- Bệ lướt dùng trục ngang x44–346. Dự báo điểm đáp sau 0,73 giây. Dải giữa cho bám, hai mép tím có gạch xiên báo trơn.
- Chở sao dùng thời gian giữ. Chọn nhịp ở Pulse Shift bằng nửa trái hay phải. Đu vòng chỉ kiểm tra sai số ngang khi nhả. Hình thoi hai bên nôi trùng ngưỡng bắt.

## 4. Hoàn thành và phục hồi

Mỗi trạm thành công đổi một đèn, hết đèn thì gửi kết quả cho phòng tập. Hụt không trừ thêm lượt. Hai lần hụt liên tiếp mở trợ giúp ở trạm. Tạm dừng huỷ kéo, giữ trạm đã hoàn thành. Retry do phòng tập quản lý. Quy tắc chi phí, lưu và phát thưởng nằm ngoài bài tập.

## 5. Kiến trúc

[PetExercise.cs](PetExercise.cs) nắm luật chung và điều phối từng thao tác tới [CorePress](CorePress.cs), [InkShapes](InkShapes.cs), [DriftPads](DriftPads.cs) và [TideRelay](TideRelay.cs). Không thay đổi dữ liệu tiến hoá trong các lớp này. Các bộ phận mới trên cơ thể không làm thay đổi mục tiêu, lực hay kích thước vùng trúng.

## 6. Đồ hoạ và phản hồi

[PetExerciseArt](PetExerciseArt.cs) vẽ rãnh, đèn, ngọc, gờ, khuôn và hướng dẫn bằng một lớp UI dùng chung. Hình thoi, vạch xiên, ký hiệu vai và dấu hoàn thành bổ sung cho màu. Thú 3D thật do phòng đặt theo toạ độ chân, độ nghiêng, co giãn và kích thước. Các thao tác dùng mô phỏng riêng theo từng môn. Không thay thế vật lý kéo của Slime.

## 7. Độ khó và chi phí

Bài cơ bản có ba trạm. Bài phối hợp có bốn, thử thách có năm. Không đếm ngược. Mốc 25–60 giây ở bài gốc và 60–90 giây ở bài phối hợp cần đo với người chơi. Thời gian chạy kịch bản tự động không đại diện cho người chơi. Khuôn dùng mặt nạ 25 bit. Trò chơi không tạo GameObject, vật liệu hoặc camera riêng khi cập nhật.

### Hạng riêng theo bài

Số lượt nhận thưởng ở hạng hiện hành quyết định thử thách lần tới. Hạng 1 dùng bài gốc. Các hạng 2–5 lần lượt dùng 1, 2, 3 và 4 chiến thắng. Từ lần thắng thứ 5, Mix xoay biến thể ở độ khó hạng 5. Cùng số lần thắng cho cùng đề. Thất bại, thoát hoặc chơi lại cùng lượt không đổi đề. Play original vẫn tính 4+1 và tài nguyên vào tiến hoá, giữ nguyên hạng.

| Cơ chế | Thay đổi trên bài đã qua |
|---|---|
| Đẩy và giữ tải | Đổi bên và điểm thả, tốc độ nén tăng tối đa 12%. Giữ thăng bằng lâu hơn tối đa 0,34 giây. |
| Nhảy lên bệ | Đổi phía, cao độ và pha chuyển động. Nửa bề rộng vùng bám thu hẹp tối đa 5 đơn vị trên khung 390. |
| In hình và nối cầu | Đổi nhánh và hướng. Hình tối đa 15 ô, cầu tối đa 13 ô, mọi ô đều nối với gốc. |
| Chở sao và đu | Đổi nhịp và phía đích. Dung sai thả sao giảm tối đa 48 ms mỗi phía, vùng đón đu hẹp tối đa 4 đơn vị mỗi phía. |
| Bảy phòng Slime | 0 → 1 → 2 → 2 → 3 sao, hạng 4 đổi cặp. Bán kính quét tâm từ 88 xuống 76, 65 rồi 56 mm trong thế giới game. Hạng 5 có 8 bố trí mỗi phòng. |

Từ lần hụt liên tiếp thứ hai, các bài canh lực, thời gian và vị trí nới dung sai về mức gốc theo từng trạm. Khuôn cho sửa từng ô. Sao dùng quét đoạn giữa hai mẫu tâm khối hạt. Mỗi Retry trong phòng cộng 12 mm bán kính, tối đa ba lần và giữ sao đã có. Thoát thiếu sao có thể thử lại hoặc kết thúc theo bài gốc.

## 8. Kiểm chứng

Với hồ sơ cũ, S5 mở sớm sau E2 nếu đã qua S1. Khi chơi lại hạng 5, ngôi sao giữa ở cách bố trí thứ hai đặt tại (396, −68) mm thay cho (426, −86) mm. [Hai quỹ đạo đo trên macOS](../../../../Tools/Tests/PetStarRoutes.cs) cho thấy bé có thể cất đà ở hai mép khác nhau sau khi qua khe. Vùng thu sao giữ nguyên bán kính 56 mm. Điểm vẽ và điểm thu dùng cùng toạ độ.

[PetExerciseProof.TestAll](PetExerciseProof.cs) chạy 24 bài ở bước thời gian 15, 30, 60, 120 Hz qua cùng đầu vào với người chơi. Cả bốn tần số đều chạy hai cách, thao tác thẳng và thao tác ngẫu nhiên rồi huỷ để phục hồi. Chín mốc lượt thắng, mỗi mốc 192 lượt, đạt 1.728/1.728 lượt giải. [Các lượt chạy macOS](../../../../Docs/Verification/COghePetLife/Training/checks.txt) dùng hồ sơ thử riêng.

## 9. Thiết bị

Chưa có số đo GPU, bộ nhớ hoặc khung hình trên máy thật cho riêng các bài này. Tần số mô phỏng ở mục 8 là đầu vào kiểm thử. Cần kiểm tra thêm thú nhiều vây ở E9 có che mục tiêu hay không và thao tác trên điện thoại màn nhỏ, máy tính bảng.

## 10. Điều kiện tích hợp

Cùng mã môn/bài và thứ tự với [PetLifeModel](../Model/PetLifeModel.cs). Thêm bài cần kiểm tra vị trí bit trong lưu trữ, mốc mở, điểm phụ, bài tiền đề và thêm lượt giải lẫn phục hồi. Giữ bảy mã Slime ổn định khi mở rộng danh mục.
