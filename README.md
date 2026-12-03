# Phần 1: Thông tin sinh viên - đề tài đồ án
## Sinh viên thực hiện:
1. Trần Phú An -  24810310440
2. Nguyễn Doãn Dương - 24810310447
3. Đỗ Lê Gia Bảo - 24810310414
## Đề tài: Xây dựng phần mềm quản lý giao dịch ngân hàng ADB Bank
## Giới thiệu tổng quan:
1. Phần giao diện: có tổng cộng 10 giao diện
2. Phần cấu trúc thư mục: chia làm 4 thư mục lớn( DAL, BLL, DTO và GUI cùng các class kèm theo
3. Phần kết luận
# Phần 2: Hướng dẫn chạy và ảnh giao diện
## Màn hình đăng nhập
<img width="940" height="657" alt="GD_Dangnhap" src="https://github.com/user-attachments/assets/1c42ab1f-255f-4cb4-a598-7c37d980b7b3" />
<br>- Để đăng nhập vào trang chủ ta có thể nhập số thẻ và PIN để vào giao diện trang chủ (TK để thử: 9704000011112222, PIN: 123456)
<br>- Trường hợp khi nhập tài khoản có trạng thái đóng sẽ hiển thị thông báo như hình, ngoài ra khi nhập sai thông tin hoặc để trống cũng sẽ có nhắc nhở (TK để thử: 9704000055556666, PIN: 111111)
<img width="942" height="660" alt="GD_Dangnhap(LoiTKbikhoa)" src="https://github.com/user-attachments/assets/db50654f-5acb-4723-a15d-3e0d0d44b6bd" />

## Màn hình đăng ký

<br>  Ngay tại màn hình đăng nhập nhấn nút đăng ký thì màn hình đăng kí sẽ hiện lên với form đăng kí có sẵn. Khi nhập xong thông tin và đăng kí sẽ hiển thị thông báo đăng kí tài khoản thành công. Xong bấm quay lại để trở về màn hình đăng nhập
<img width="937" height="663" alt="GD_DangkyTK" src="https://github.com/user-attachments/assets/715c505d-e3a9-426b-8854-bdf31abd11a4" />

## Màn hình trang chủ

<br>  Sau khi đăng nhập tài khoản thành công sẽ vào được giao diện trang chủ. Tại màn hình này sẽ hiển thị một số thông tin chính của tài khoản và các nút chức năng
<img width="1247" height="865" alt="GD_Trangchu" src="https://github.com/user-attachments/assets/959bb9dd-dd2a-4785-8533-913e1bc61405" />

## Màn hình rút tiền

<br>  Trên màn hình trang chủ chọn chức năng rút tiền, khi đó sẽ chuyển sang màn hình rút tiền cùng form rút tiền có sẵn. Chọn số tiền cần rút và ấn xác nhận khi đó sẽ có thông báo hiện lên như hình
<img width="1238" height="860" alt="GD_Ruttien" src="https://github.com/user-attachments/assets/3e258c18-eed9-4e83-ac5c-8abd8e132f73" />
<br>  Sau khi nhấn xác nhận rút tiền sẽ có thông báo cho lựa chọn xem biên lai( hoặc không). Nếu chọn có sẽ xuất hiện biên lai giao dịch

## Màn hình biên lai giao dịch

<br>Một ảnh ví dụ về biên lai giao dịch( rút tiền)
<br><img width="570" height="683" alt="GD_BienLai" src="https://github.com/user-attachments/assets/836c6786-3fde-42c0-b413-e6c8702054b2" />

## Màn hình chuyển tiền

<br>  Tại trang chủ chọn chức năng chuyển tiền, giao diện chuyển tiền xuất hiện cùng form có sẵn. Điền thông tin TK nhận tiền (TK để thử: STK:100010002), sau đó nhấn "Kiểm tra" để hiển thị tên chủ STK. Nhập số tiền cần chuyển và xác nhận. Sau khi chuyển cũng có thông báo nhận biên lai như chức năng rút tiền( gọi chung là chức năng giao dịch).
<img width="1245" height="860" alt="GD_Chuyentien" src="https://github.com/user-attachments/assets/d6898c51-6170-4e87-a54f-bedd85010c53" />

## Màn hình lịch sử giao dịch

<br>- Tại trang chủ chọn chức năng lịch sử giao dịch, chi tiết lịch sử giao dịch sẽ hiện như sau:
<img width="1246" height="861" alt="GD_Lichsugiaodich" src="https://github.com/user-attachments/assets/5ad350ee-d606-4eb5-a648-9451a3f6c2e0" />
<br>- Mọi giao dịch sẽ được lưu lại ở trang giao diện này( Thử tạo giao dịch để kiểm tra)

## Màn hình thông tin khách hàng

<br>  Tại trang chủ nhấn chọn chức năng thông tin khách hàng, form có sẵn sẽ hiện lên. Tại đây có thể xem hoặc chỉnh sửa thông tin nếu cần rồi lưu lại thông tin
<img width="1245" height="858" alt="GD_ThongtinTK" src="https://github.com/user-attachments/assets/3a40482e-80f6-4d1a-99ff-701ab61acb9c" />

## Màn hình thông tin tài khoản thẻ

<br> Tại trang chủ nhấn chọn chức năng thông tin tài khoản thẻ, màn hình giao diện sẽ xuất hiện kèm form sẵn có. Tại đây có thông tin thẻ và có thể thay đổi mã PIN ngay tại trang giao diện này ở mục bảo mật quản lý thẻ.
<img width="1245" height="858" alt="GD_Thongtinthe" src="https://github.com/user-attachments/assets/12dd4bdf-88c8-411c-8321-3e95757d4357" />

# Phần 3: Tổng kết

<br>  Trên đây là toàn bộ thông tin của nhóm sinh viên thực hiện đề tài và hướng dẫn chạy thử chương trình kèm ảnh minh hoạ. Về phần đề tài nhóm đã thống nhất chọn và phân chia công việc cụ thể( chi tiết hơn ở Báo Cáo Chuyên Đề). Bài làm của nhóm đã tổng hợp tất cả các kiến thức đã được học trên lớp, ngoài ra tự tìm hiểu thêm để bài làm được hoàn chỉnh. Cảm ơn thầy đã đọc và mong có nhận xét từ phía thầy.
<br>
<br>Chúng em xin kết thúc tại đây!


