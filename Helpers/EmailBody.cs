using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;

namespace API_CRAFTISTIC.Helpers
{
    public static class EmailBody
    {
        public static string EmailStringBody(string email, string emailToken)
        {
            return $@"
                        <html>
                           <head></head>
                           <body style=""margin:0;padding:0;font-family: Arial, Helvetica, sans-serif;"">
                              <div style=""height: auto;background: linear-gradient(to top, #d3b898 50%, #8c5e34 90%) no-repeat;width:400px;padding:30px; border-radius: 10px;"">
                                 <div>
                                    <div style=""text-align: center;"">
                                       <h1 style=""font-size: 24px; color: #333; font-weight: 700; margin-bottom: 20px;"">Reset Your Password</h1>
                                       <p style=""font-size: 16px; color: #333; line-height: 1.5; margin-bottom: 20px;"">
                                          You're receiving this e-mail because you requested a password reset for your Futi account.
                                       </p>
                                       <p style=""font-size: 16px; color: #333; line-height: 1.5; margin-bottom: 30px;"">
                                          Please tap the button below to choose a new password.
                                       </p>
                                       <a href=""http://localhost:4200/resetpassword?email={email}&code={emailToken}"" target=""_blank"" 
                                          style=""background:#8c5e34;color: white;border-radius: 5px;display: block;margin: 0px auto;width: 60%;text-align:center;text-decoration:none;padding: 12px;border: none;font-size: 16px;"">
                                          Reset Password
                                       </a>
                                       <p style=""font-size: 16px; color: #333; line-height: 1.5; margin-top: 30px;"">
                                          Kind Regards, <br><br>Crafty Studio
                                       </p>
                                    </div>
                                 </div>
                              </div>
                           </body>
                        </html>
            ";
        }
        public static string OrderConfirmationBody(OrderDto order)
        {
            var itemRows = string.Join("", order.Items.Select(item => $@"
                <tr>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">{item.Name}</td>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">{item.Quantity}</td>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">Ksh {item.PriceAtPurchase:F2}</td>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">Ksh {(item.Quantity * item.PriceAtPurchase):F2}</td>
                </tr>
            "));

            return $@"
                <html>
                    <head></head>
                    <body style=""margin:0;padding:0;font-family: Arial, Helvetica, sans-serif;"">
                        <div style=""height: auto;background: linear-gradient(to top, #d3b898 50%, #8c5e34 90%) no-repeat;width:600px;padding:30px; border-radius: 10px;"">
                            <div style=""text-align: center;"">
                                <h1 style=""font-size: 24px; color: #333; font-weight: 700; margin-bottom: 20px;"">Order Confirmation</h1>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                                    Hi {order.Email},<br><br>
                                    Thank you for your order! We're excited to let you know that your order has been successfully placed.
                                </p>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                                    <strong>Order ID:</strong> {order.Id}<br>
                                    <strong>Order Date:</strong> {order.OrderedAt:dd MMMM yyyy}<br>
                                    <strong>Order Type:</strong> {order.OrderType}<br>
                                    <strong>Delivery Address:</strong> {order.Address}
                                </p>
                                <table style=""width:100%; border-collapse: collapse; margin-top: 20px;"">
                                    <thead>
                                        <tr style=""background-color: #f2f2f2;"">
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Item</th>
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Quantity</th>
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Price</th>
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Total</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {itemRows}
                                    </tbody>
                                </table>
                                <p style=""font-size: 18px; color: #333; font-weight: bold; margin-top: 20px;"">
                                    Grand Total: Ksh {order.TotalAmount:F2}
                                </p>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5; margin-top: 30px;"">
                                    We'll notify you once your order is out for delivery.<br><br>
                                    Kind Regards,<br>Crafty Studio
                                </p>
                            </div>
                        </div>
                    </body>
                </html>
            ";
        }

        public static string AdminOrderNotificationBody(OrderDto order)
        {
            var itemRows = string.Join("", order.Items.Select(item => $@"
                <tr>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">{item.Name}</td>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">{item.Quantity}</td>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">Ksh {item.PriceAtPurchase:F2}</td>
                    <td style=""padding: 8px; border: 1px solid #ddd;"">Ksh {(item.Quantity * item.PriceAtPurchase):F2}</td>
                </tr>
            "));

            return $@"
                <html>
                    <head></head>
                    <body style=""margin:0;padding:0;font-family: Arial, Helvetica, sans-serif;"">
                        <div style=""height: auto;background: linear-gradient(to top, #d3b898 50%, #8c5e34 90%) no-repeat;width:600px;padding:30px; border-radius: 10px;"">
                            <div style=""text-align: center;"">
                                <h1 style=""font-size: 24px; color: #333; font-weight: 700; margin-bottom: 20px;"">New Order Received</h1>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                                    A new order has been placed on Crafty Studio.
                                </p>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                                    <strong>Order ID:</strong> {order.Id}<br>
                                    <strong>Order Date:</strong> {order.OrderedAt:dd MMMM yyyy}<br>
                                    <strong>Status:</strong> {order.Status}<br>
                                    <strong>Order Type:</strong> {order.OrderType}<br>
                                    <strong>Total Amount:</strong> Ksh {order.TotalAmount:F2}
                                </p>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                                    <strong>Customer Name:</strong> {order.Email}<br>
                                    <strong>Email:</strong> {order.Email}<br>
                                    <strong>Delivery Address:</strong> {order.Address}
                                </p>
                                <table style=""width:100%; border-collapse: collapse; margin-top: 20px;"">
                                    <thead>
                                        <tr style=""background-color: #f2f2f2;"">
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Item</th>
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Quantity</th>
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Unit Price</th>
                                            <th style=""padding: 8px; border: 1px solid #ddd;"">Total</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {itemRows}
                                    </tbody>
                                </table>
                                <p style=""font-size: 16px; color: #333; line-height: 1.5; margin-top: 30px;"">
                                    Please proceed with order processing and fulfillment.<br><br>
                                    Regards,<br>Crafty Studio System
                                </p>
                            </div>
                        </div>
                    </body>
                </html>
            ";
        }

        public static string VerificationCodeBody(string fullName, string code)
        {
            return $@"
        <html>
           <head></head>
           <body style=""margin:0;padding:0;font-family: Arial, Helvetica, sans-serif;"">
              <div style=""max-width: 520px; margin: 40px auto; background: linear-gradient(to top, #d3b898 40%, #8c5e34 100%); padding: 40px; border-radius: 16px; box-shadow: 0 15px 35px rgba(0,0,0,0.15);"">
                 <div style=""background: white; border-radius: 12px; padding: 40px; text-align: center;"">
                    <h1 style=""color: #8c5e34; font-size: 30px; margin: 0 0 20px 0; font-weight: bold;"">
                       Verify Your Email
                    </h1>
                    <p style=""font-size: 17px; color: #555; line-height: 1.7; margin-bottom: 30px;"">
                       Hello <strong>{fullName}</strong>,<br><br>
                       Welcome to <strong>Crafty Studio</strong>! To complete your registration, please enter the verification code below:
                    </p>

                    <div style=""background: #8c5e34; color: white; font-size: 38px; font-weight: bold; letter-spacing: 15px; padding: 20px 10px; border-radius: 12px; margin: 30px auto; display: inline-block;"">
                       {code.Insert(3, " ")}
                    </div>

                    <p style=""color: #777; font-size: 15px; margin: 30px 0;"">
                       This code will expire in <strong>10 minutes</strong> for security.
                    </p>

                    <div style=""margin-top: 40px; padding-top: 20px; border-top: 1px solid #eee; color: #999; font-size: 14px;"">
                       <p>Handcrafted with love in Kenya<br>
                       © 2025 Crafty Studio • All rights reserved</p>
                    </div>
                 </div>
              </div>
           </body>
        </html>";
        }

        public static string AdminContactMessageBody(ContactMessageDto message)
        {
            return $@"
        <html>
            <head></head>
            <body style=""margin:0;padding:0;font-family: Arial, Helvetica, sans-serif;"">
                <div style=""height: auto;background: linear-gradient(to top, #d3b898 50%, #8c5e34 90%) no-repeat;width:600px;padding:30px; border-radius: 10px;"">
                    <div style=""text-align: center;"">
                        <h1 style=""font-size: 24px; color: #333; font-weight: 700; margin-bottom: 20px;"">New Contact Message</h1>
                        <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                            A new contact message has been submitted via Crafty Studios.
                        </p>
                        <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                            <strong>Name:</strong> {message.Name}<br>
                            <strong>Email:</strong> {message.Email}<br>
                            <strong>Submitted At:</strong> {DateTime.Now:dd MMMM yyyy HH:mm}
                        </p>
                        <div style=""text-align: left; margin-top: 20px; padding: 15px; border: 1px solid #ddd; background-color: #f9f9f9; border-radius: 5px;"">
                            <p style=""font-size: 16px; color: #333; line-height: 1.5;"">
                                <strong>Message:</strong><br>
                                {message.Message}
                            </p>
                        </div>
                        <p style=""font-size: 16px; color: #333; line-height: 1.5; margin-top: 30px;"">
                            Please respond to the customer as soon as possible.<br><br>
                            Regards,<br>Crafty Studios System
                        </p>
                    </div>
                </div>
            </body>
        </html>
    ";
        }
    }

}
