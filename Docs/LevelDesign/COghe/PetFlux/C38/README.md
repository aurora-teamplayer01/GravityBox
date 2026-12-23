# C38 · Cyclone · Mắt bão

## 1. Định danh, phạm vi và trạng thái

Flux Lab · 23/12/2026 · Codex · Đang kiểm chứng. Campaign 38/40, ID `coghe.pet.c38`. [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) dựng `Assets/Playable/COgheSlimeS138.unity` và `Room38.asset` từ [bố trí mới](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs). Giữ [hồ sơ Hot Circuit](../../PetMagnet/C38/README.md) để đối chiếu.

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | [Bản vẽ](room.svg) và [luật thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac, cùng chuỗi kéo thả với Retry ở nhịp mô phỏng 30 và 60 Hz |
| Hoàn thiện và nghiệm thu | Đối chiếu [nhật ký kiểm chứng](../../../../Verification/PetFlux/README.md) về thiết bị, lưu và hồi quy. Cần thử nhịp cửa bằng tay |

## 2. Mục tiêu và nhịp chơi

Sau khi học đổi hướng ở C37, người chơi cần tìm khoảng lặng giữa ba trống quay so le. Bám mặt dưới hai bệ để mở khóa. Sau khi đủ cả ba chốt, chủ động lao trở xuống sàn có thể đưa COghe tới lỗ trên nóc nhanh hơn việc leo tiếp. Một cú thả đúng nhịp xuyên cột gió, lọt cửa và thoát luôn. Chỉ báo tín hiệu lực và tình trạng khóa, người chơi tự chọn thứ tự chốt.

## 3. Bản vẽ, camera và thao tác

![C38 nhìn chính diện](room.svg)

Hộp rộng 2.360 mm, cao 2.340 mm. Xuất phát từ sàn trái tại x = 168 mm. E ở trần, x = 1.190 mm, ngay phía trên quạt. Khe trượt dưới tấm trơn trái cao 54 mm. Hình chiếu các vành trống để hở hành lang thẳng khoảng 194 mm giữa x = 1.086,5 và 1.280 mm. Máy quay đi theo COghe, dừng khi ngắm. Xem bản đồ bằng cách giữ nút, rồi kéo ngược hướng bật và thả.

## 4. Tuyến thử và phục hồi

| Thao tác | Tín hiệu | Nếu lỡ đà |
| --- | --- | --- |
| Bật lên vách trái rồi phóng chéo dưới bệ | A sáng ở mặt dưới cao 674 mm | Tận dụng vách để đổi độ cao. Mặt trên có laser |
| Hạ về sàn, trượt qua khe, vượt chân tấm nảy rồi tới vách phải | Thân ép thấp, vươn lại và bám vách | Nếu trống đẩy lệch, đáp về dải an toàn ngoài laser giữa sàn |
| Phóng xuống dọc vách phải rồi bật ngược lên | B sáng tại cao độ 414 mm | Sát sàn có lò xo bật cao. Lấy lại đà dọc vách hoặc từ mặt bệ phải |
| Từ cao độ khoảng 1.500 mm, bật chéo trái và lướt dưới bệ cao | C sáng ở mặt dưới cao 1.620 mm, E mở | Nếu chạm cạnh phải thay vì bụng bệ, hạ điểm phóng. Mốc hồi nằm phía trên |
| Hạ về đáy, trượt vào trục gió rồi thả thẳng đứng ngay khi cửa bắt đầu thu | Gió đưa thân qua ba vành trống, tất cả 32 hạt vượt E | Lệch trục sẽ bị hất ngang. Bám lại vách, chọn lúc cửa thu. Tránh đợi lâu trên laser |

Tuyến khác cần thử thêm là mượn ray trái để lên cực từ rồi cắt qua cột gió từ trên cao. Các chốt giữ trạng thái khi rơi. Retry sau khi thua đặt lại cơ quan. Không cần cắt hay đi qua ống trung chuyển.

## 5. Cơ chế dùng chung

| Bộ phận | Tác động |
| --- | --- |
| Trống dưới, giữa và trên | Tốc độ vành lần lượt −4,2 / +4,3 / −4,4 m/s. Dấu dương quay ngược chiều kim đồng hồ. Điểm va chạm quyết định hướng hất. Mỗi trống chỉ cấp thêm lực một lần trong một cú thả |
| Quạt và cửa | Quạt gia tốc lên 16,8 m/s² trong vùng rộng 338 mm. Cửa ở cao độ 1.885 mm thu về phải theo chu kỳ 2,5 giây và tránh đóng khi đuôi còn trong khe |
| Hai cánh ngoài | Ray trái kéo lên với tốc độ đích 4,85 m/s, phía trên là cực từ đảo chiều mỗi 1,7 giây. Phải có lò xo, tấm nảy nghiêng và vùng gel hãm đà trên bệ C |

[Mô phỏng lực](../../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) tính vận tốc khi va và lực tác dụng theo vùng. Power ở sàn trái, khiên trên bệ phải thấp, mốc hồi trên bệ phải cao. Đã qua bằng lực cơ bản, không cần mua hoặc nhận trợ lực.

## 6. Phản hồi

Theo [phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md), hướng quay của vành và luồng gió phải đọc được ngay khi ngắm. Kiểm tra chốt C phát sáng từ dưới, âm trống phân biệt được với tiếng gió và hiệu ứng khi lọt E.

## 7. Độ khó và chi phí

So với C37, góc nhảy, vị trí ngang và thời điểm phải cùng chính xác cho cú cuối. Lượt thử từ khoảng x = 1.105 mm bị đẩy về đáy, còn từ x = 1.197 mm cùng hướng phóng đã qua trọn. Ký sinh ở đáy và vách phải làm đường leo khó hơn. Có thuốc cạnh ray trái và gần trần.

## 8. Chơi thử và hồi quy

Tuyến A → B → C → E qua bằng 15 lần thả trong [bài kiểm tra kéo thả](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs). Trong lần ghi hình dọc 430 × 932, hai ký sinh giảm lực 32%. Vận tốc phóng cuối chỉ còn 2,31 m/s nhưng vẫn thoát được nhờ quạt. Rà thêm khi chạm cạnh trống trên, lướt ngang cửa lúc đóng, bám sai mặt bệ C, hồi về trên bệ rồi quay xuống kích chốt, và khi chuyển nền giữa cú phóng.

## 9. Hiệu năng trên thiết bị

Đo riêng chi phí ba trống, 32 hạt qua cột gió và camera tăng tốc lên trần theo [quy trình mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Nhịp phát lại trên Mac không đại diện cho FPS iPhone.

## 10. Tích hợp, tương thích và nghiệm thu

Vị trí lưu 1/37. Kiểm tra khôi phục chốt, sao, mốc hồi và ký sinh. Lượt hợp lệ đầu mở C39 và nhận 3.906 XP, chơi lại 1.302 XP theo [bảng thưởng](../../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs). Kiểm tra cập nhật một lần khi rời phòng. Bản thử mở sẵn tất cả phòng không dùng làm bằng chứng nhận XP.
