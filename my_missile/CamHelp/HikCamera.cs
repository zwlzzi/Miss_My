using HalconDotNet;
using MvCamCtrl.NET;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Missile.CamHelp
{
    using ImageCallBack = MyCamera.cbOutputdelegate;
    using ExceptionCallBack = MyCamera.cbExceptiondelegate;
    using static MvCamCtrl.NET.MyCamera;

    public class HikCamera
    {
        public const bool CO_FAIL = false;
        public const bool CO_OK = true;
        public MyCamera m_MyCamera = new MyCamera();
        public bool m_bCamIsOK;                //相机是否存在
        public uint m_nImageWidth;             //图像宽度
        public uint m_nImageHeight;            //图像高度
        public bool m_bIsColor;                //是否彩色相机，true为彩色，false为黑白
        public MyCamera.MvGvspPixelType m_nPixelType;

        public uint m_nHeatBeat = 10000; //心跳频率
        public MyCamera.cbOutputExdelegate ImageCallbackEx;
        public MyCamera.cbOutputdelegate ImageCallback;
        MyCamera.MV_CHUNK_DATA_CONTENT stChunkInfo;// Chunk结构体信息
        public bool isConnected = false;
        public void InitialCam(string CamSN, float exposureTime)
        {
            try
            {
                int nRet;
                MyCamera.MV_CC_DEVICE_INFO_LIST pDeviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
                nRet = MyCamera.MV_CC_EnumDevices_NET(MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref pDeviceList);
                if (0 != nRet)
                {
                    throw new Exception("检索相机失败，相机连接失败");
                }

                bool bSN_OK = false;
                int nIndex;
                MyCamera.MV_CC_DEVICE_INFO device = new MyCamera.MV_CC_DEVICE_INFO();
                //获取选择的设备信息,判断SN是否匹配
                for (int i = 0; i < pDeviceList.nDeviceNum; i++)
                {
                    device = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(pDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));
                    if (device.nTLayerType == MyCamera.MV_GIGE_DEVICE)
                    {
                        IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stGigEInfo, 0);
                        MyCamera.MV_GIGE_DEVICE_INFO gigeInfo = (MyCamera.MV_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_GIGE_DEVICE_INFO));
                        if (gigeInfo.chSerialNumber == CamSN)
                        {
                            bSN_OK = true;
                            nIndex = i;
                            break;
                        }
                        else
                            bSN_OK = false;

                    }
                    else if (device.nTLayerType == MyCamera.MV_USB_DEVICE)
                    {
                        IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stUsb3VInfo, 0);
                        MyCamera.MV_USB3_DEVICE_INFO usbInfo = (MyCamera.MV_USB3_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_USB3_DEVICE_INFO));
                        if (usbInfo.chSerialNumber == CamSN)
                        {
                            bSN_OK = true;
                            nIndex = i;

                            break;
                        }
                        else
                            bSN_OK = false;
                    }
                }
                if (!bSN_OK)
                    throw new Exception($"2D 相机{CamSN}相机连接失败");
                else
                    //创建相机
                    nRet = m_MyCamera.MV_CC_CreateDevice_NET(ref device);
                if (0 != nRet)
                {
                    throw new Exception($"2D 相机{CamSN}创建相机连接失败");
                }
                //打开相机
                nRet = m_MyCamera.MV_CC_OpenDevice_NET();
                if (0 != nRet)
                {
                    throw new Exception($"2D 相机{CamSN}相机打开失败");
                }
                m_bCamIsOK = true;
              
                SetImageBuffer((UInt32)2);
                MyCamera.MV_IMAGE_BASIC_INFO pstInfo = new MyCamera.MV_IMAGE_BASIC_INFO();

                //查询相机是黑白相机还是彩色相机
                nRet = m_MyCamera.MV_CC_GetImageInfo_NET(ref pstInfo);
                m_nImageWidth = pstInfo.nWidthMax;
                m_nImageHeight = pstInfo.nHeightMax;
                m_nPixelType = (MyCamera.MvGvspPixelType)pstInfo.enPixelType;
                //PixelType_Gvsp_Mono8 = 17301505,
                //创建图像缓存
                if (pstInfo.enPixelType == (uint)(MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono8))
                {

                    m_bIsColor = false;
                }
                if (pstInfo.enPixelType == (uint)(MyCamera.MvGvspPixelType.PixelType_Gvsp_RGB8_Packed))
                {

                    m_bIsColor = true;
                }

                SetHeartBeat(m_nHeatBeat);
                UInt32 nHeartBeat;
                GetHeartBeat(out nHeartBeat);

                //设置采集连续模式
                SetEnumValue("AcquisitionMode", 2);

                nRet = m_MyCamera.MV_CC_SetFloatValue_NET("ExposureTime", exposureTime);
                if (nRet != MyCamera.MV_OK)
                {
                    throw new Exception($"设置海康相机曝光值失败。错误代码：{nRet:x8}。s");
                }
                m_bCamIsOK = true;
                //设置相机工触发模式
                SetTriggerMode(false);
                //SetExternalTrigger(false);
                // ch:注册回调函数 | en:Register image callback
                /*ImageCallback = new cbOutputdelegate(ImageCallbackFunc);
                RegisterImageCallBack(ImageCallback, IntPtr.Zero);*/
                ImageCallbackEx = new cbOutputExdelegate(ImageCallbackEXFunc);
                nRet = m_MyCamera.MV_CC_RegisterImageCallBackEx_NET(ImageCallbackEx, IntPtr.Zero);
                if (nRet != MyCamera.MV_OK)
                {
                    throw new Exception($"海康相机注册回调函数失败，错误代码：{nRet:x8}");
                }
                nRet = m_MyCamera.MV_CC_StartGrabbing_NET();
                if (nRet != MyCamera.MV_OK)
                {
                    throw new Exception($"开始取图失败，错误代码：{nRet:x8}");
                }
                isConnected = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"2D 相机{CamSN}相机连接失败,错误:{ex.Message}");
            }
        }
        public void TriggerOnce()
        {

            int rtn = m_MyCamera.MV_CC_TriggerSoftwareExecute_NET();
        }

        public EventHandler<MyCamera.MV_SAVE_IMG_TO_FILE_PARAM> CameraCallBackHander;

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        private void ImageCallbackFunc(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO pFrameInfo, IntPtr pUser)
        {
            MyCamera.MV_SAVE_IMAGE_PARAM_EX stSaveParam = new MyCamera.MV_SAVE_IMAGE_PARAM_EX();
            stSaveParam.enImageType = MyCamera.MV_SAVE_IAMGE_TYPE.MV_Image_Bmp;
            stSaveParam.enPixelType = pFrameInfo.enPixelType;
            stSaveParam.pData = pData;
            stSaveParam.nDataLen = pFrameInfo.nFrameLen;
            stSaveParam.nHeight = pFrameInfo.nHeight;
            stSaveParam.nWidth = pFrameInfo.nWidth;
            stSaveParam.pImageBuffer = pUser;
            stSaveParam.nBufferSize = (uint)(pFrameInfo.nHeight * pFrameInfo.nWidth * 3 + 2048);
            stSaveParam.nJpgQuality = 80;
            int nRet = m_MyCamera.MV_CC_SaveImageEx_NET(ref stSaveParam);
            if (MyCamera.MV_OK != nRet)
            {
                Console.WriteLine("Save Image failed:{0:x8}", nRet);
            }

            byte[] data = new byte[stSaveParam.nImageLen];
            Marshal.Copy(pUser, data, 0, (int)stSaveParam.nImageLen);


        }
        private void ImageCallbackEXFunc(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
        {


            var stSaveFileParam = new MyCamera.MV_SAVE_IMG_TO_FILE_PARAM();

            if (pFrameInfo.nFrameLen == 0)
            {
                return;
            }
            stSaveFileParam.enImageType = MyCamera.MV_SAVE_IAMGE_TYPE.MV_Image_Jpeg;
            stSaveFileParam.enPixelType = pFrameInfo.enPixelType;
            stSaveFileParam.pData = pData;
            stSaveFileParam.nDataLen = pFrameInfo.nFrameLen;
            stSaveFileParam.nHeight = pFrameInfo.nHeight;
            stSaveFileParam.nWidth = pFrameInfo.nWidth;
            // if (MyCamera.MV_SAVE_IAMGE_TYPE.MV_Image_Bmp == MyCamera.MV_SAVE_IAMGE_TYPE.MV_Image_Jpeg)
            {
                stSaveFileParam.nQuality = 99;// 0-99
            }

            if (CameraCallBackHander != null)
            {
                CameraCallBackHander(this, stSaveFileParam);
            }
        }

        public void SaveImage(string imagePath, MyCamera.MV_SAVE_IMG_TO_FILE_PARAM stSaveFileParam)
        {
            stSaveFileParam.iMethodValue = 2;
            stSaveFileParam.pImagePath = imagePath;
            // 保存图片
            int nRet = m_MyCamera.MV_CC_SaveImageToFile_NET(ref stSaveFileParam);
            if (nRet != MyCamera.MV_OK)
            {
                throw new Exception("海康相机取图后保存图片失败。");
            }
        }

        private bool IsMonoPixelFormat(MyCamera.MvGvspPixelType enType)
        {
            switch (enType)
            {
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono12_Packed:
                    return true;
                default:
                    return false;
            }
        }

        private bool IsColorPixelFormat(MyCamera.MvGvspPixelType enType)
        {
            switch (enType)
            {
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_RGB8_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BGR8_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_RGBA8_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BGRA8_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV422_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV422_YUYV_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR12_Packed:
                    return true;
                default:
                    return false;
            }
        }
        public void CameraClear()
        {
            m_MyCamera.MV_CC_CloseDevice_NET();
            m_MyCamera.MV_CC_DestroyDevice_NET();
        }
        //设置触发模式
        //提示：为了降低开发难度，初学者可以在MVS中修改触发参数并保存：上升/下降沿触发，触发延时，防抖延时
        public bool SetTriggerMode(bool bOn = true)
        {
            bool bRtn;
            if (!m_bCamIsOK)
                return false;
            if (bOn)
                bRtn = SetEnumValue("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON);
            else
                bRtn = SetEnumValue("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF);
            //触发源选择:0 - Line0;
            //           1 - Line1;
            //           2 - Line2;
            //           3 - Line3;
            //           4 - Counter;
            //           7 - Software;
            //            SetEnumValue("TriggerSource", nSource);
            //            m_nSource = nSource;
            return bRtn;
        }

        public bool SetTriggerSource(MV_CAM_TRIGGER_SOURCE nSource)
        {
            bool rtn = SetEnumValue("TriggerSource", (uint)nSource);
            return rtn;
        }

        public bool SetExposureTime(double dValue)
        {

            if (!m_bCamIsOK)
                return false;
            bool nRet;
            SetEnumValue("ExposureAuto", 0);

            nRet = SetFloatValue("ExposureTime", (float)dValue);
            if (nRet != CO_OK)
            {
                return CO_FAIL;
            }
            return true;
        }

        //设置增益
        public bool SetGain(double dValue)
        {
            if (!m_bCamIsOK)
                return false;
            bool nRet;
            SetEnumValue("GainAuto", 0);
            nRet = SetFloatValue("Gain", (float)dValue);
            if (nRet != CO_OK)
            {
                return CO_FAIL;
            }
            return true;
        }


        //查询曝光：dValue曝光值
        public bool GetExposureTime(out double dValue)
        {

            dValue = -999;
            if (!m_bCamIsOK)
                return false;
            float fExposure = 0;
            if (!GetFloatValue("ExposureTime", ref fExposure))
                return false;
            dValue = fExposure;
            return CO_OK;
        }

        //查询增益：dValue增益值
        public bool GetGain(out double dValue)
        {
            dValue = -999;
            if (!m_bCamIsOK)
                return false;
            float fGain = 0;
            if (!GetFloatValue("Gain", ref fGain))
                return false;
            dValue = fGain;
            return CO_OK;
        }

        public bool GetHeartBeat(out UInt32 nValue)
        {
            nValue = 0;
            if (!m_bCamIsOK)
                return CO_FAIL;

            if (!GetIntValue("GevHeartbeatTimeout", ref nValue))
                return CO_FAIL;
            return CO_OK;
        }

        public bool SetHeartBeat(UInt32 nValue)
        {
            if (!m_bCamIsOK)
                return CO_FAIL;

            if (!SetIntValue("GevHeartbeatTimeout", nValue))
                return CO_FAIL;
            return CO_OK;
        }
        /****************************************************************************
      * @fn           GetIntValue
      * @brief        获取Int型参数值
      * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
      * @param        pnValue               OUT       返回值
      * @return       成功：0；错误：-1
      ****************************************************************************/
        private bool GetIntValue(string strKey, ref UInt32 pnValue)
        {

            MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
            int nRet = m_MyCamera.MV_CC_GetIntValue_NET(strKey, ref stParam);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }

            pnValue = stParam.nCurValue;

            return CO_OK;
        }


        /****************************************************************************
         * @fn           SetIntValue
         * @brief        设置Int型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        nValue                IN        设置参数值，具体取值范围参考HikCameraNode.xls文档
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool SetIntValue(string strKey, UInt32 nValue)
        {

            int nRet = m_MyCamera.MV_CC_SetIntValue_NET(strKey, nValue);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }



        /****************************************************************************
         * @fn           GetFloatValue
         * @brief        获取Float型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        pValue                OUT       返回值
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool GetFloatValue(string strKey, ref float pfValue)
        {
            MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
            int nRet = m_MyCamera.MV_CC_GetFloatValue_NET(strKey, ref stParam);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }

            pfValue = stParam.fCurValue;

            return CO_OK;
        }


        /****************************************************************************
         * @fn           SetFloatValue
         * @brief        设置Float型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        fValue                IN        设置参数值，具体取值范围参考HikCameraNode.xls文档
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool SetFloatValue(string strKey, float fValue)
        {
            int nRet = m_MyCamera.MV_CC_SetFloatValue_NET(strKey, fValue);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }


        /****************************************************************************
         * @fn           GetEnumValue
         * @brief        获取Enum型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        pnValue               OUT       返回值
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool GetEnumValue(string strKey, ref UInt32 pnValue)
        {
            MyCamera.MVCC_ENUMVALUE stParam = new MyCamera.MVCC_ENUMVALUE();
            int nRet = m_MyCamera.MV_CC_GetEnumValue_NET(strKey, ref stParam);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }

            pnValue = stParam.nCurValue;

            return CO_OK;
        }



        /****************************************************************************
         * @fn           SetEnumValue
         * @brief        设置Float型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        nValue                IN        设置参数值，具体取值范围参考HikCameraNode.xls文档
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool SetEnumValue(string strKey, UInt32 nValue)
        {
            int nRet = m_MyCamera.MV_CC_SetEnumValue_NET(strKey, nValue);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }



        /****************************************************************************
         * @fn           GetBoolValue
         * @brief        获取Bool型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        pbValue               OUT       返回值
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool GetBoolValue(string strKey, ref bool pbValue)
        {
            int nRet = m_MyCamera.MV_CC_GetBoolValue_NET(strKey, ref pbValue);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }

            return CO_OK;
        }


        /****************************************************************************
         * @fn           SetBoolValue
         * @brief        设置Bool型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        bValue                IN        设置参数值，具体取值范围参考HikCameraNode.xls文档
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool SetBoolValue(string strKey, bool bValue)
        {
            int nRet = m_MyCamera.MV_CC_SetBoolValue_NET(strKey, bValue);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }


        /****************************************************************************
         * @fn           GetStringValue
         * @brief        获取String型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        strValue              OUT       返回值
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool GetStringValue(string strKey, ref string strValue)
        {
            MyCamera.MVCC_STRINGVALUE stParam = new MyCamera.MVCC_STRINGVALUE();
            int nRet = m_MyCamera.MV_CC_GetStringValue_NET(strKey, ref stParam);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }

            strValue = stParam.chCurValue;

            return CO_OK;
        }


        /****************************************************************************
         * @fn           SetStringValue
         * @brief        设置String型参数值
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @param        strValue              IN        设置参数值，具体取值范围参考HikCameraNode.xls文档
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool SetStringValue(string strKey, string strValue)
        {
            int nRet = m_MyCamera.MV_CC_SetStringValue_NET(strKey, strValue);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }


        /****************************************************************************
         * @fn           CommandExecute
         * @brief        Command命令
         * @param        strKey                IN        参数键值，具体键值名称参考HikCameraNode.xls文档
         * @return       成功：0；错误：-1
         ****************************************************************************/
        private bool CommandExecute(string strKey)
        {
            int nRet = m_MyCamera.MV_CC_SetCommandValue_NET(strKey);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }


        /****************************************************************************
        * @fn           GetOneFrame
        * @brief        获取一帧图像数据
        * @param        pData                 IN-OUT            数据数组指针
        * @param        pnDataLen             IN                数据大小
        * @param        nDataSize             IN                数组缓存大小
        * @param        pFrameInfo            OUT               数据信息
        * @return       成功：0；错误：-1
        ****************************************************************************/
        private int GetOneFrame(IntPtr pData, ref UInt32 pnDataLen, UInt32 nDataSize, ref MyCamera.MV_FRAME_OUT_INFO pFrameInfo)
        {
            pnDataLen = 0;
            int nRet = m_MyCamera.MV_CC_GetOneFrame_NET(pData, nDataSize, ref pFrameInfo);
            pnDataLen = (uint)(pFrameInfo.nWidth * pFrameInfo.nHeight * (((((UInt32)pFrameInfo.enPixelType) >> 16) & 0x00ff) >> 3));
            if (MyCamera.MV_OK != nRet)
            {
                return nRet;
            }

            return nRet;
        }

        /****************************************************************************
        * @fn           RegisterImageCallBack
        * @brief        注册取流回调函数
        * @param        CallBackFunc          IN        回调函数
        * @param        pUser                 IN        用户参数
        * @return       成功：0；错误：-1
        ****************************************************************************/
        public bool RegisterImageCallBack(ImageCallBack CallBackFunc, IntPtr pUser)
        {
            int nRet;
            nRet = m_MyCamera.MV_CC_RegisterImageCallBack_NET(CallBackFunc, pUser);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }


        /****************************************************************************
         * @fn           RegisterExceptionCallBack
         * @brief        注册异常回调函数
         * @param        CallBackFunc          IN        回调函数
         * @param        pUser                 IN        用户参数
         * @return       成功：0；错误：-1
         ****************************************************************************/
        public bool RegisterExceptionCallBack(ExceptionCallBack CallBackFunc, IntPtr pUser)
        {
            int nRet;
            nRet = m_MyCamera.MV_CC_RegisterExceptionCallBack_NET(CallBackFunc, pUser);
            if (MyCamera.MV_OK != nRet)
            {
                return CO_FAIL;
            }
            return CO_OK;
        }

        public bool SetImageBuffer(UInt32 val = 1)
        {
            int nRet;//-2147483645
            // 设置图片缓存个数(配置文件设置)
            nRet = m_MyCamera.MV_CC_SetImageNodeNum_NET(val);
            if (nRet != MyCamera.MV_OK)
            {
                throw new Exception($"相机设置取图缓存个数失败。。错误代码：{nRet:x8}");
            }
            return CO_OK;
        }

    }
}
