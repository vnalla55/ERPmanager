using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;

namespace Rogue.API.Helpers
{
    public class SaveDoc
    {
        public SaveDoc()
        {

        }

        /// <summary>
        /// Saves an image from a base64 string to a file in a specified subfolder based on the image type.
        /// </summary>
        /// <param name="base64img">The base64-encoded image data, which may include a data URL prefix.</param>
        /// <param name="imageType">The type of image to determine the subfolder for saving.</param>
        /// <param name="outputImgFilename">The filename for the saved image, excluding the extension.</param>
        /// <param name="_hostingEnvironment">The hosting environment used to determine the root path for saving the image.</param>
        /// <param name="imageSendType">Indicates whether the image data is provided as a URL or raw base64 data.</param>
        /// <returns>The full filename of the saved image, including its extension.</returns>
        /// <remarks>
        /// This method converts the base64 image data to a byte array and saves it as a file in a subfolder
        /// determined by the <paramref name="imageType"/>. If <paramref name="imageSendType"/> is <see cref="ImageSendType.URL"/>,
        /// the method first converts the URL to base64 data. The method creates the necessary directory if it does not exist.
        /// The extension of the saved image is determined from the base64 data. Any exceptions during the process are thrown
        /// to be handled by the caller.
        /// </remarks>
        public string SaveImage(string base64img, ImageTypeEnum imageType, string outputImgFilename, IHostEnvironment _hostingEnvironment, ImageSendType imageSendType)
        {
            string extenstion = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(base64img))
                {
                    string imgSubFolder = string.Empty;
                    if (imageType == ImageTypeEnum.CertificateImage)
                    {
                        imgSubFolder = "CertificateImage";
                    }
                    else if (imageType == ImageTypeEnum.PurchaseOrderDocument)
                    {
                        imgSubFolder = "PurchaseOrderDocument";
                    }
                    else if (imageType == ImageTypeEnum.ExpenseDocument)
                    {
                        imgSubFolder = "ExpenseReceipts";
                    }
                    else if (imageType == ImageTypeEnum.VendorDocument)
                    {
                        imgSubFolder = "VendorDocuments";
                    }
                    else if (imageType == ImageTypeEnum.VendorPOInvoice)
                    {
                        imgSubFolder = "VendorPOInvoice";
                    }
                    else if (imageType == ImageTypeEnum.AssetDocument)
                    {
                        imgSubFolder = "AssetDocument";
                    }
                    else if (imageType == ImageTypeEnum.AssetPhotos)
                    {
                        imgSubFolder = "AssetPhotos";
                    }
                    else if (imageType == ImageTypeEnum.UserPerformanceReview)
                    {
                        imgSubFolder = "UserPerformanceReview";
                    }
                    else if (imageType == ImageTypeEnum.CompanyProfileLogo)
                    {
                        imgSubFolder = "CompanyProfileLogo";
                    }
                    else if (imageType == ImageTypeEnum.UserProfilePhoto)
                    {
                        imgSubFolder = "UserProfilePhoto";
                    }
                    else if (imageType == ImageTypeEnum.ApplicationconfigurationLogo)
                    {
                        imgSubFolder = "ApplicationconfigurationLogo";
                    }
                    else if (imageType == ImageTypeEnum.JobTicketInvoiceDocument)
                    {
                        imgSubFolder = "JobTicketInvoiceDocument";
                    }
                    else if (imageType == ImageTypeEnum.POInvoiceAttachement)
                    {
                        imgSubFolder = "POInvoiceAttachement";
                    }
                    else if (imageType == ImageTypeEnum.CustomerAttachment)
                    {
                        imgSubFolder = "CustomerAttachment";
                    }
                    else if (imageType == ImageTypeEnum.FTInvoicePDF)
                    {
                        imgSubFolder = "JobticketInvoice";
                    }
                    else if (imageType == ImageTypeEnum.JobTicketDocuments)
                    {
                        imgSubFolder = "JobticketDocuments";
                    }
                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imgSubFolder));
                    if (!System.IO.Directory.Exists(folderPath))
                    {
                        System.IO.Directory.CreateDirectory(folderPath);
                    }

                    if (imageSendType == ImageSendType.URL)
                    {
                        base64img = ConvertImageUrlToBase64img(base64img);
                        base64img = "data:image/png;base64," + base64img;
                    }

                    //var raw = base64img.Split('/')[0]; //get raw data with type extention ,
                    //var data = base64img.Split(',')[1]; //get base64 data
                    //var info = base64img.Split('/')[1]; // gets type extention mp3 base64
                    //ext = info.Split(';')[0]; // splits header mp3 only use this for comparison against malicous file
                    //var name = base64img.Split('|')[0]; //splits name info
                    //System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", outputImgFilename, ext)), Convert.FromBase64String(data));
                    extenstion = GetFileExtension(base64img);
                    System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", outputImgFilename, extenstion)), Convert.FromBase64String(base64img));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return outputImgFilename + "." + extenstion;
        }

        /// <summary>
        /// Generates the URL of an image file based on its filename and type.
        /// </summary>
        /// <param name="filename">The name of the image file, including extension.</param>
        /// <param name="imageType">The type of image, which determines the subfolder in which the image is stored.</param>
        /// <returns>The URL of the image file.</returns>
        /// <remarks>
        /// This method constructs the URL by combining a base path, the determined subfolder based on <paramref name="imageType"/>,
        /// and the specified <paramref name="filename"/>. The subfolder is chosen from predefined options based on the image type.
        /// The resulting URL points to the image's location within the "Resources" directory.
        /// </remarks>
        public string GetImageURL(string filename, ImageTypeEnum imageType)
        {
            string imgSubFolder = string.Empty;
            if (imageType == ImageTypeEnum.CertificateImage)
            {
                imgSubFolder = "CertificateImage";
            }
            else if (imageType == ImageTypeEnum.PurchaseOrderDocument)
            {
                imgSubFolder = "PurchaseOrderDocument";
            }
            else if (imageType == ImageTypeEnum.ExpenseDocument)
            {
                imgSubFolder = "ExpenseReceipts";
            }
            else if (imageType == ImageTypeEnum.VendorDocument)
            {
                imgSubFolder = "VendorDocuments";
            }
            else if (imageType == ImageTypeEnum.VendorPOInvoice)
            {
                imgSubFolder = "VendorPOInvoice";
            }
            else if (imageType == ImageTypeEnum.AssetDocument)
            {
                imgSubFolder = "AssetDocument";
            }
            else if (imageType == ImageTypeEnum.AssetPhotos)
            {
                imgSubFolder = "AssetPhotos";
            }
            else if (imageType == ImageTypeEnum.UserPerformanceReview)
            {
                imgSubFolder = "UserPerformanceReview";
            }
            else if (imageType == ImageTypeEnum.CompanyProfileLogo)
            {
                imgSubFolder = "CompanyProfileLogo";
            }
            else if (imageType == ImageTypeEnum.FTInvoicePDF)
            {
                imgSubFolder = "JobticketInvoice";
            }
            else if (imageType == ImageTypeEnum.UserProfilePhoto)
            {
                imgSubFolder = "UserProfilePhoto";
            }
            else if (imageType == ImageTypeEnum.ProjectInvoicePDF)
            {
                imgSubFolder = "ProjectInvoice";
            }
            else if (imageType == ImageTypeEnum.ChangeOrderInvoicePDF)
            {
                imgSubFolder = "ChangeOrderInvoice";
            }
            else if (imageType == ImageTypeEnum.ApplicationconfigurationLogo)
            {
                imgSubFolder = "ApplicationconfigurationLogo";
            }
            else if (imageType == ImageTypeEnum.QuoteInvoicePDF)
            {
                imgSubFolder = "QuotePdf";
            }
            else if (imageType == ImageTypeEnum.JobTicketInvoiceDocument)
            {
                imgSubFolder = "JobTicketInvoiceDocument";
            }
            else if (imageType == ImageTypeEnum.POInvoiceAttachement)
            {
                imgSubFolder = "POInvoiceAttachement";
            }
            else if (imageType == ImageTypeEnum.JobTicketFile)
            {
                imgSubFolder = "JobTicketFile";
            }
            else if (imageType == ImageTypeEnum.CustomerAttachment)
            {
                imgSubFolder = "CustomerAttachment";
            }
            else if (imageType == ImageTypeEnum.JobTicketDocuments)
            {
                imgSubFolder = "JobticketDocuments";
            }

            string folderPath = string.Format("{0}/{1}/{2}", "", "Resources", imgSubFolder);
            string strURL = string.Format("{0}/{1}", folderPath, !string.IsNullOrEmpty(filename) ? filename : "");

            return strURL;
        }

        /// <summary>
        /// Converts an image URL to a Base64-encoded string.
        /// </summary>
        /// <param name="url">The URL of the image to be converted.</param>
        /// <returns>A Base64-encoded string representation of the image. Returns an empty string if an error occurs.</returns>
        /// <remarks>
        /// This method fetches the image from the specified URL, reads its byte content, and then converts that byte array into a Base64-encoded string.
        /// If the URL is invalid or an error occurs during the fetching process, the method will return an empty string.
        /// </remarks>
        public string ConvertImageUrlToBase64img(string url)
        {
            byte[] buf;

            try
            {
                WebProxy myProxy = new WebProxy();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);

                HttpWebResponse response = (HttpWebResponse)req.GetResponse();
                Stream stream = response.GetResponseStream();

                using (BinaryReader br = new BinaryReader(stream))
                {
                    int len = (int)(response.ContentLength);
                    buf = br.ReadBytes(len);
                    br.Close();
                }

                stream.Close();
                response.Close();
                return Convert.ToBase64String(buf, 0, buf.Length);
            }

            catch
            {
                buf = null;
            }
            return null;
        }

        /// <summary>
        /// Deletes an image file from the server based on the provided name and image type.
        /// </summary>
        /// <param name="name">The name of the image file to be deleted.</param>
        /// <param name="imageType">The type of image which determines the subfolder path where the image is stored.</param>
        /// <param name="hostEnvironment">The hosting environment used to determine the root path for the image file.</param>
        /// <remarks>
        /// The method constructs the file path using the image type to determine the appropriate subfolder and then deletes the file from that path.
        /// If the file name is "NoImage.png", the method will not perform any deletion.
        /// If the file exists, it will be deleted; otherwise, no action will be taken.
        /// </remarks>
        public void DeleteImage(string name, ImageTypeEnum imageType, IHostEnvironment hostEnvironment)
        {
            if (name == "NoImage.png")
            {
                return;
            }
            string imgSubFolder = string.Empty;
            if (imageType == ImageTypeEnum.CertificateImage)
            {
                imgSubFolder = "CertificateImage";
            }
            else if (imageType == ImageTypeEnum.PurchaseOrderDocument)
            {
                imgSubFolder = "PurchaseOrderDocument";
            }
            else if (imageType == ImageTypeEnum.ExpenseDocument)
            {
                imgSubFolder = "ExpenseReceipts";
            }
            else if (imageType == ImageTypeEnum.VendorDocument)
            {
                imgSubFolder = "VendorDocuments";
            }
            else if (imageType == ImageTypeEnum.VendorPOInvoice)
            {
                imgSubFolder = "VendorPOInvoice";
            }
            else if (imageType == ImageTypeEnum.AssetDocument)
            {
                imgSubFolder = "AssetDocument";
            }
            else if (imageType == ImageTypeEnum.AssetPhotos)
            {
                imgSubFolder = "AssetPhotos";
            }
            else if (imageType == ImageTypeEnum.UserPerformanceReview)
            {
                imgSubFolder = "UserPerformanceReview";
            }
            else if (imageType == ImageTypeEnum.CompanyProfileLogo)
            {
                imgSubFolder = "CompanyProfileLogo";
            }
            else if (imageType == ImageTypeEnum.FTInvoicePDF)
            {
                imgSubFolder = "JobticketInvoice";
            }
            else if (imageType == ImageTypeEnum.UserProfilePhoto)
            {
                imgSubFolder = "UserProfilePhoto";
            }
            else if (imageType == ImageTypeEnum.ProjectInvoicePDF)
            {
                imgSubFolder = "ProjectInvoice";
            }
            else if (imageType == ImageTypeEnum.ChangeOrderInvoicePDF)
            {
                imgSubFolder = "ChangeOrderInvoice";
            }
            else if (imageType == ImageTypeEnum.ApplicationconfigurationLogo)
            {
                imgSubFolder = "ApplicationconfigurationLogo";
            }
            else if (imageType == ImageTypeEnum.QuoteInvoicePDF)
            {
                imgSubFolder = "QuotePdf";
            }
            else if (imageType == ImageTypeEnum.JobTicketInvoiceDocument)
            {
                imgSubFolder = "JobTicketInvoiceDocument";
            }
            else if (imageType == ImageTypeEnum.JobTicketFile)
            {
                imgSubFolder = "JobTicketFile";
            }
            else if (imageType == ImageTypeEnum.JobTicketDocuments)
            {
                imgSubFolder = "JobticketDocuments";
            }

            imgSubFolder = imgSubFolder + "/" + name;
            var filePath = System.IO.Path.Combine(hostEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imgSubFolder));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        /// <summary>
        /// Deletes multiple image files from the server based on the provided list of names and image type.
        /// </summary>
        /// <param name="names">A list of image file names to be deleted.</param>
        /// <param name="imageType">The type of image which determines the subfolder path where the images are stored.</param>
        /// <param name="hostEnvironment">The hosting environment used to determine the root path for the image files.</param>
        /// <remarks>
        /// The method iterates over the list of image file names and calls <see cref="DeleteImage"/> for each file.
        /// If an exception occurs during the deletion process, it is re-thrown to be handled by the calling code.
        /// </remarks>
        public void DeleteImages(List<string> names, ImageTypeEnum imageType, IHostEnvironment hostEnvironment)
        {
            try
            {
                foreach (var item in names)
                {
                    DeleteImage(item, imageType, hostEnvironment);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// To demonstrate extraction of file extension from base64 string.
        /// </summary>
        /// <param name="base64String">base64 string.</param>
        /// <returns>Henceforth file extension from string.</returns>
        public static string GetFileExtension(string base64String)
        {
            var data = base64String.Substring(0, 5);

            switch (data.ToUpper())
            {
                case "IVBOR":
                    return "png";
                case "/9J/4":
                    return "jpg";
                case "AAAAF":
                    return "mp4";
                case "JVBER":
                    return "pdf";
                case "AAABA":
                    return "ico";
                case "UMFYI":
                    return "rar";
                case "E1XYD":
                    return "rtf";
                case "U1PKC":
                    return "txt";
                case "MQOWM":
                case "77U/M":
                    return "srt";
                default:
                    if (base64String.Substring(22, 5).ToUpper() == "IVBOR")
                        return "png";
                    else
                        return string.Empty;

            }
        }

    }

    public enum ImageTypeEnum
    {
        CertificateImage = 1,
        PurchaseOrderDocument = 2,
        ExpenseDocument = 3,
        VendorDocument = 4,
        Attachments = 5,
        VendorPOInvoice = 6,
        AssetDocument = 7,
        AssetPhotos = 8,
        UserPerformanceReview = 9,
        CompanyProfileLogo = 10,
        POReceiveItemDocument = 11,
        FTInvoicePDF = 12,
        UserProfilePhoto = 13,
        ProjectInvoicePDF = 14,
        ChangeOrderInvoicePDF = 15,
        ApplicationconfigurationLogo = 16,
        QuoteInvoicePDF = 17,
        JobTicketInvoiceDocument = 18,
        POInvoiceAttachement = 19,
        JobTicketFile = 20,
        CustomerAttachment = 21,
        JobTicketDocuments = 22,
    }

    public enum ImageSendType : int
    {
        [Description("Image URL")]
        URL = 1,
        [Description("Base64")]
        Base64 = 2,
    }

}
