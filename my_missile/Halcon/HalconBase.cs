using HalconDotNet;
using System;

namespace Missile.Halcon
{
    public class HalconBase
    {
        //private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// hwindow显示图片
        /// </summary>
        /// <param name="window"></param>
        /// <param name="imagePath"></param>
        public static void ShowImage(HWindow window, string imagePath)
        {
            var image = new HImage();
            try
            {
                window.ClearWindow();
                image.Dispose();
                image = new HImage(imagePath);

                SetPart(window, image);
                window.DispImage(image);
            }
            catch (Exception ex)
            {
                //Logger.Error(ex.Message);
            }
            finally
            {
                image.Dispose();
            }
        }

        // Procedures 
        // Local procedures 
        public static void SetPart(HTuple hv_WindowHandle, HObject ho_Image)
        {            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            // Initialize local and output iconic variables 
            try
            {

                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_Height - 1, hv_Width - 1);

            }
            catch (Exception ex)
            {
                //Logger.Error(ex.Message);
            }
            finally
            {

                hv_Width.Dispose();
                hv_Height.Dispose();
            }
            return;
        }


    }
}
