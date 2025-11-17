using Microsoft.Extensions.Logging;
using Rogue.API.Controllers;
using Rogue.API.Repository;
using SendGrid.Helpers.Mail;
using SendGrid;
using System;
using System.Net;
using System.Net.Mail;
using Rogue.Common.DBModels;
using Attachment = System.Net.Mail.Attachment;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Graph;
using System.IO;
using Microsoft.Graph.Me.SendMail;

namespace Rogue.API.Helpers
{
    public interface IEmailHelper
    {
        /// <summary>
        /// Sends an email to the specified address with the given subject and body.
        /// </summary>
        /// <param name="toMailAddress">The recipient's email address. Multiple addresses can be separated by commas.</param>
        /// <param name="subject">The subject of the email.</param>
        /// <param name="body">The body of the email. This will be sent as HTML.</param>
        /// <param name="fromName">Optional. The name to display as the sender. If not provided, the sender's name will be empty.</param>
        /// <param name="attachment">Optional. An attachment to include with the email. If not provided, no attachment will be added.</param>
        /// <returns>
        /// Returns <c>true</c> if the email was sent successfully; otherwise, <c>false</c>.
        /// If the email fails to send, the method catches the exception and returns <c>false</c>.
        /// </returns>
        /// <remarks>
        /// This method uses settings from the <see cref="_emailSettingRepo"/> to configure the SMTP client for sending the email.
        /// The email is sent using the provided recipient addresses, subject, body, and optional attachment.
        /// </remarks>
        bool SendEmail(string toMailAddress, string subject, string body, string fromName = "", Attachment attachment = null);
        bool SendEmailMultipleAttchment(string toMailAddress, string subject, string body, string fromName = "", System.Collections.Generic.List<Attachment> attachment = null);
        Task<bool> SendEmailToCustomer(string toMailAddress, string subject, string body, string fromName = "", System.Collections.Generic.List<Attachment> attachment = null);
    }

    public class EmailHelper : IEmailHelper
    {
        private readonly IEmailSettingsRepo _emailSettingRepo;
        private readonly ILogger<EmailHelper> _logger;
        private readonly IConfiguration _configuration;

        public EmailHelper(IEmailSettingsRepo emailSettingRepo,
                           ILogger<EmailHelper> logger, IConfiguration configuration)
        {
            _emailSettingRepo = emailSettingRepo;
            _logger = logger;
            _configuration = configuration;
        }

        public bool SendEmail(string toMailAddress, string subject, string body, string fromName = "", Attachment attachment = null)
        {

            try
            {
                var emailSetting = _emailSettingRepo.GetEmailSetting();
                var emailService = _configuration.GetSection("EmailService")?.Value;

                if (!string.IsNullOrWhiteSpace(emailService) && string.Equals(emailService, "SendGrid", StringComparison.OrdinalIgnoreCase))
                {
                    //if (model == null || (model.To.Count <= 0 && model.Cc.Count <= 0 && model.Bcc.Count <= 0) ||
                    //    string.IsNullOrWhiteSpace(model.HtmlContent))

                    //    return false;

                    // Configure Sendgrid client
                    var client = new SendGridClient(emailSetting.FromMailPassword);

                    // Prepare Sendgrid email message
                    var message = new SendGridMessage()
                    {
                        From = new EmailAddress(emailSetting.FromMailUsername, fromName),
                        Subject = subject,
                        //PlainTextContent = model.PlainTextContent,
                        HtmlContent = body
                    };

                    foreach (var address in toMailAddress.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        message.AddTo(address);

                    var attachmentContent = string.Empty;
                    if (attachment != null)
                    {
                        using (System.IO.MemoryStream mStream = new System.IO.MemoryStream())
                        {
                            if (attachment.ContentStream != null)
                            {
                                attachment.ContentStream.CopyTo(mStream);
                                byte[] imageArray = mStream.ToArray();
                                attachmentContent = Convert.ToBase64String(imageArray);
                            }
                        }
                        message.AddAttachment(attachment.Name, attachmentContent);
                    }


                    // Configure To recepients
                    //foreach (var toRecepient in model.To)
                    //    message.AddTo(toRecepient);

                    // Configure CC recepients
                    //foreach (var ccRecepient in model.Cc)
                    //    message.AddCc(ccRecepient);

                    //// Configure BCC recepients
                    //foreach (var bccRecepient in model.Bcc)
                    //    message.AddBcc(bccRecepient);

                    // Send email message
                    var response = client.SendEmailAsync(message).Result;

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation($"SendGridHelper - SendEmail - Error: {response.Body.ReadAsStringAsync().Result}");
                        return false;
                    }

                    return true;

                }
                else
                {
                    using (MailMessage message = new MailMessage())
                    {
                        var smtp = new SmtpClient();
                        message.From = new MailAddress(emailSetting.FromMailAddress, fromName != null ? fromName : "");
                        if (!string.IsNullOrEmpty(toMailAddress))
                        {
                            foreach (var address in toMailAddress.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                                message.To.Add(new MailAddress(address));

                            message.Subject = subject;
                            message.IsBodyHtml = true; //to make message body as html  
                            message.Body = body;

                            if (attachment != null)
                                message.Attachments.Add(attachment); //Add Single Attachment if exist

                            smtp.Port = emailSetting.Port; //Setting From EmailSettings Table
                            smtp.Host = emailSetting.Host; //Setting From EmailSettings Table
                            smtp.EnableSsl = emailSetting.EnableSsl; //Setting From EmailSettings Table
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(emailSetting.FromMailUsername, emailSetting.FromMailPassword);
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                            smtp.Send(message);
                        }
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailHelper - SendEmail - Error: {ex}");
                return false;
            }
        }

        public bool SendEmailMultipleAttchment(string toMailAddress, string subject, string body, string fromName = "", System.Collections.Generic.List<Attachment> attachment = null)
        {

            try
            {
                var emailSetting = _emailSettingRepo.GetEmailSetting();
                var emailService = _configuration.GetSection("EmailService")?.Value;

                if (!string.IsNullOrWhiteSpace(emailService) && string.Equals(emailService, "SendGrid", StringComparison.OrdinalIgnoreCase))
                {
                    //if (model == null || (model.To.Count <= 0 && model.Cc.Count <= 0 && model.Bcc.Count <= 0) ||
                    //    string.IsNullOrWhiteSpace(model.HtmlContent))

                    //    return false;

                    // Configure Sendgrid client
                    var client = new SendGridClient(emailSetting.FromMailPassword);

                    // Prepare Sendgrid email message
                    var message = new SendGridMessage()
                    {
                        From = new EmailAddress(emailSetting.FromMailUsername, fromName),
                        Subject = subject,
                        //PlainTextContent = model.PlainTextContent,
                        HtmlContent = body
                    };

                    foreach (var address in toMailAddress.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        message.AddTo(address);

                    var attachmentContent = string.Empty;
                    if (attachment != null)
                    {
                        foreach (var attachmentItem in attachment)
                        {
                            using (System.IO.MemoryStream mStream = new System.IO.MemoryStream())
                            {
                                if (attachmentItem.ContentStream != null)
                                {
                                    attachmentItem.ContentStream.CopyTo(mStream);
                                    byte[] imageArray = mStream.ToArray();
                                    attachmentContent = Convert.ToBase64String(imageArray);
                                }
                            }
                            message.AddAttachment(attachmentItem.Name, attachmentContent);
                        }
                    }


                    // Configure To recepients
                    //foreach (var toRecepient in model.To)
                    //    message.AddTo(toRecepient);

                    // Configure CC recepients
                    //foreach (var ccRecepient in model.Cc)
                    //    message.AddCc(ccRecepient);

                    //// Configure BCC recepients
                    //foreach (var bccRecepient in model.Bcc)
                    //    message.AddBcc(bccRecepient);

                    // Send email message
                    var response = client.SendEmailAsync(message).Result;

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation($"SendGridHelper - SendEmail - Error: {response.Body.ReadAsStringAsync().Result}");
                        return false;
                    }

                    return true;

                }
                else
                {
                    using (MailMessage message = new MailMessage())
                    {
                        var smtp = new SmtpClient();
                        message.From = new MailAddress(emailSetting.FromMailAddress, fromName != null ? fromName : "");
                        if (!string.IsNullOrEmpty(toMailAddress))
                        {
                            foreach (var address in toMailAddress.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                                message.To.Add(new MailAddress(address));

                            message.Subject = subject;
                            message.IsBodyHtml = true; //to make message body as html  
                            message.Body = body;

                            if (attachment != null)
                                foreach (var item in attachment)
                                {
                                    message.Attachments.Add(item);
                                }

                            smtp.Port = emailSetting.Port; //Setting From EmailSettings Table
                            smtp.Host = emailSetting.Host; //Setting From EmailSettings Table
                            smtp.EnableSsl = emailSetting.EnableSsl; //Setting From EmailSettings Table
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(emailSetting.FromMailUsername, emailSetting.FromMailPassword);
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                            smtp.Send(message);
                        }
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailHelper - SendEmail - Error: {ex}");
                return false;
            }
        }

        public async Task<bool> SendEmailToCustomer(string toMailAddress, string subject, string body, string fromName = "", System.Collections.Generic.List<Attachment> attachments = null)
        {
            try
            {
                var emailSetting = _emailSettingRepo.GetAzureEmailSettings();



                var client = GetGraphClient(emailSetting.TenantId, emailSetting.ClientId, emailSetting.ClientSecret);

                var clientSecretCredential = new ClientSecretCredential(
            emailSetting.TenantId,
            emailSetting.ClientId,
            emailSetting.ClientSecret);

                var graphClient = new GraphServiceClient(clientSecretCredential);

                var recipients = new List<Microsoft.Graph.Models.Recipient>
                {
                    new Microsoft.Graph.Models.Recipient
                    {
                        EmailAddress = new Microsoft.Graph.Models.EmailAddress { Address = toMailAddress }
                    }
                };

                var graphAttachments = new List<Microsoft.Graph.Models.Attachment>();
                if (attachments != null)
                {
                    foreach (var attachment in attachments)
                    {
                        byte[] fileBytes;
                        using (var ms = new MemoryStream())
                        {
                            attachment.ContentStream.CopyTo(ms);
                            fileBytes = ms.ToArray();
                        }

                        graphAttachments.Add(new Microsoft.Graph.Models.FileAttachment
                        {
                            Name = attachment.Name,
                            ContentBytes = fileBytes,
                            ContentType = attachment.ContentType.MediaType
                        });
                    }
                }

                // Create the email message
                var message = new Microsoft.Graph.Models.Message
                {
                    Subject = subject,
                    Body = new Microsoft.Graph.Models.ItemBody
                    {
                        ContentType = Microsoft.Graph.Models.BodyType.Html,
                        Content = body
                    },
                    ToRecipients = recipients,
                    Attachments = graphAttachments
                };

                // Send the email
                await graphClient.Users[emailSetting.AccountsReceivablesEmail]
                .SendMail
                .PostAsync(new Microsoft.Graph.Users.Item.SendMail.SendMailPostRequestBody
                {
                    Message = message
                });


                _logger.LogInformation("Email sent successfully!");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailHelper - SendEmailToCustomer - Error: {ex}");
                return false;
            }
        }

        private GraphServiceClient GetGraphClient(string tenantId, string clientId, string clientSecret)
        {
            var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret);
            return new GraphServiceClient(clientSecretCredential);
        }

        private string GetOAuth2Token(string tenantId, string clientId, string clientSecret)
        {
            string tokenEndpoint = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";
            var client = new HttpClient();

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "scope", "https://outlook.office365.com/.default" },
                { "grant_type", "client_credentials" }
            });

            HttpResponseMessage response = client.PostAsync(tokenEndpoint, content).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var json = JObject.Parse(result);
                return json["access_token"]?.ToString();
            }

            return null;
        }
    }
}
