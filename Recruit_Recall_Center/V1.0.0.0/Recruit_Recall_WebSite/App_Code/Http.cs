using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for Http
/// </summary>
public class Http
{
    public class Codec : NameValueCollection
    {
        private const string AMPERSAND = "&";
        private const string EQUALS = "=";
        private static readonly char[] AMPERSAND_CHAR_ARRAY = AMPERSAND.ToCharArray();
        private static readonly char[] EQUALS_CHAR_ARRAY = EQUALS.ToCharArray();

        /// <summary>
        /// Returns the built request string of all name/value pairs in the Hashtable
        /// </summary>
        /// <returns></returns>
        public string Encode()
        {
            StringBuilder sb = new StringBuilder();
            bool firstPair = true;
            foreach (string kv in AllKeys)
            {
                string name = UrlEncode(kv);
                string value = UrlEncode(this[kv]);
                if (!firstPair)
                {
                    sb.Append(AMPERSAND);
                }
                sb.Append(name).Append(EQUALS).Append(value);
                firstPair = false;
            }
            return sb.ToString();
        }

        /// <summary>
        /// Decoding the string
        /// </summary>
        /// <param name="nvpstring"></param>
        public void Decode(string str)
        {
            Clear();
            foreach (string nvp in str.Split(AMPERSAND_CHAR_ARRAY))
            {
                string[] tokens = nvp.Split(EQUALS_CHAR_ARRAY);
                if (tokens.Length >= 2)
                {
                    string name = UrlDecode(tokens[0]);
                    string value = UrlDecode(tokens[1]);
                    this[name] = value;

                }
            }
        }

        private string UrlDecode(string s) { return HttpUtility.UrlDecode(s); }
        private string UrlEncode(string s) { return HttpUtility.UrlEncode(s); }

    }


    public class Request
    {
        private int _timeout = 60000;
        public int Timeout
        {
            get { return _timeout; }
            set { _timeout = value; }
        }

        public Codec Send(string url, Codec codec)
        {
            return Send(url, codec, _timeout);
        }

        public Codec Send(string url, Codec codec, int timeout)
        {

            string strPost = codec.Encode();
            byte[] bytPost = Encoding.UTF8.GetBytes(strPost);

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);

            req.Timeout = _timeout;
            req.Method = "POST";
            req.ContentType = "application/x-www-form-urlencoded;";
            req.ContentLength = bytPost.Length;


            Stream stm = null;
            Codec encoder = new Codec();

            try
            {
                encoder["state"] = "-1";
                encoder["state_description"] = "Requesting";


                stm = req.GetRequestStream();
                stm.Write(bytPost, 0, bytPost.Length);

                encoder["state"] = "-2";
                encoder["state_description"] = "Requested";
            }
            catch (WebException ex)
            {
                encoder["state"] = "-9";	// Failed to request.
                encoder["state_description"] = ex.Message;
            }
            finally
            {
                if (stm != null)
                {
                    stm.Close();
                    stm = null;
                }

            }

            // If failed to request , return
            if (encoder["state"] != "-2") return encoder;
            HttpWebResponse res = null;
            try
            {
                //Retrieve the Response returned from the NVP API call to PayPal
                res = (HttpWebResponse)req.GetResponse();
                StreamReader sr = new StreamReader(res.GetResponseStream());
                string strResponse = sr.ReadToEnd();
                sr.Close();

                // Decoding the response string to NVPEncoder.				
                Codec resEncoder = new Codec();
                resEncoder.Decode(strResponse);

                encoder["state"] = "0";
                encoder["state_description"] = "Completed";

                encoder.Add(resEncoder);

                ////for (int i = 0; i < resEncoder.Count; i++)
                ////{
                ////    encoder[resEncoder.Keys[i]] = resEncoder[i];
                ////}
            }
            catch (WebException ex)
            {
                encoder["state"] = "-3";	// Failed to retrieve response
                encoder["state_description"] = ex.Message;
            }
            finally
            {
                if (res != null)
                {
                    res.Close();
                    res = null;
                }
            }

            return encoder;

        }


    }


}