using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using JsonRequest;
using Newtonsoft.Json;

namespace HKING.Curl
{
    public class CurlHelper
    {

        public static httpresponse CurlPost<httpresponse>(string url, object JsonRequestParam)
        {
            try
            {
                var request = new Request();
                return (httpresponse)request.Execute<httpresponse>(url, JsonRequestParam, "POST");

            }
            catch (Exception ex)
            {
                throw new Exception("CurlPost Error: " + ex.Message);
            }
        }

        public static string CurlPost(string url, object JsonRequestParam)
        {
            try
            {
                var request = new Request();
                string json = JsonConvert.SerializeObject(JsonRequestParam);
                string res = (string)request.Execute(url, JsonRequestParam, "POST");
                return System.Text.RegularExpressions.Regex.Unescape(res);
            }
            catch (Exception ex)
            {
                throw new Exception("CurlPost Error: " + ex.Message);
            }
        }
        ///
        /// Get请求
        /// 
        /// 
        /// 字符串
        public static string GetHttpResponse(string url)
        {
            string result = "";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            //添加参数
            HttpWebResponse resp = (HttpWebResponse)req.GetResponse();
            Stream stream = resp.GetResponseStream();
            try
            {
                //获取内容
                using (StreamReader reader = new StreamReader(stream))
                {
                    result = reader.ReadToEnd();
                }
            }
            finally
            {
                stream.Close();
            }
            return result;
        }


        public string ftpUserID = "123";
        public string ftpPassword = "12345678";
        public string ftpURI = "ftp://192.168.36.242/ST305/";
        /// <summary>
        /// FTP 图片上传
        /// </summary>
        /// <param name="localfile">本地图片路径</param>
        /// <param name="ftpfile">上传到FTP 的文件名称</param>
        public void Upload(string localfile, string ftpfile)
        {
            FileInfo fileInf = new FileInfo(localfile);
            FtpWebRequest reqFTP;

            string url = Path.Combine(ftpURI, ftpfile);
            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(url));
            reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
            reqFTP.Method = WebRequestMethods.Ftp.UploadFile;
            reqFTP.KeepAlive = false;
            reqFTP.UseBinary = true;
            reqFTP.Timeout = 3000;
            reqFTP.ContentLength = fileInf.Length;
            int buffLength = 2048;
            byte[] buff = new byte[buffLength];
            int contentLen;
            FileStream fs = fileInf.OpenRead();
            try
            {
                Stream strm = reqFTP.GetRequestStream();
                contentLen = fs.Read(buff, 0, buffLength);
                while (contentLen != 0)
                {
                    strm.Write(buff, 0, contentLen);
                    contentLen = fs.Read(buff, 0, buffLength);
                }
                strm.Close();
                fs.Close();
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }
    }
}
