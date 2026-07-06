using HKING.Logs.Manager;
using System;
using System.Runtime.InteropServices;

namespace CameraCenter.Cameras
{
    public static class KeyenceUtil
    {
        //private static readonly Logger mLogger = LogManager.GetCurrentClassLogger();

        public struct GetParam
        {
            public int LuminanceEnabled;
            public int XPointNum;
            public int YLinenumAcquired;
            public float XPitchUm;
            public float YPitchUm;
            public float ZPitchUm;
        };

        /// <summary>
        /// DLL初始化
        /// </summary>
        public static void InitialiseDll()
        {
            NativeMethods.LJX8IF_Initialize();
        }

        /// <summary>
        /// DLL结束处理
        /// </summary>
        public static void FinalizeDll()
        {
            NativeMethods.LJX8IF_Finalize();
        }

        /// <summary>
        /// 打开基恩士3D相机
        /// </summary>
        /// <param name="deviceId"></param>
        /// <param name="ethernetConfig"></param>
        /// <param name="highSpeedPortNo"></param>
        public static void OpenDevice(int deviceId, LJX8IF_ETHERNET_CONFIG ethernetConfig, int highSpeedPortNo)
        {
            int errCode = NativeMethods.LJX8IF_EthernetOpen(deviceId, ref ethernetConfig);

            if (errCode != (int)Rc.Ok)
            {
                LogManager.Error.WriteLog($"打开基恩士3D相机失败。错误代码：{errCode}");
                throw new Exception("打开基恩士3D相机失败。");
            }
        }

        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <param name="deviceId"></param>
        public static void CloseDevice(int deviceId)
        {
            NativeMethods.LJX8IF_FinalizeHighSpeedDataCommunication(deviceId);
            NativeMethods.LJX8IF_CommunicationClose(deviceId);
        }

        /// <summary>
        /// 开始与基恩士3D相机的高速通信
        /// </summary>
        /// <param name="deviceId">相机ID(一个控制器接一个，默认是0)</param>
        /// <param name="ethernetConfig">ip地址，通信端口等信息</param>
        /// <param name="highSpeedPort">高速通信端口</param>
        /// <param name="lines">行高</param>
        /// <param name="callBack">回调函数</param>
        public static void StartHighSpeedComunication(int deviceId, LJX8IF_ETHERNET_CONFIG ethernetConfig, ushort highSpeedPort, uint lines, HighSpeedDataCallBackForSimpleArray callBack)
        {
            int errCode;
            ushort zUnit = 0;
            //var getParam = new GetParam();

            //Initialize
            errCode = NativeMethods.LJX8IF_InitializeHighSpeedDataCommunicationSimpleArray(deviceId, ref ethernetConfig, highSpeedPort, callBack, lines, (uint)deviceId);
            LogManager.Info.WriteLog(@"[初始化3D相机高速通讯]"+ errCode);

            //PreStart
            var startReq = new LJX8IF_HIGH_SPEED_PRE_START_REQUEST { bySendPosition = Convert.ToByte(2) };
            var profileInfo = new LJX8IF_PROFILE_INFO();
            errCode = NativeMethods.LJX8IF_PreStartHighSpeedDataCommunication(deviceId, ref startReq, ref profileInfo);
            LogManager.Info.WriteLog(@"[预开始3D相机高速通讯]"+ errCode);

            //zUnit （获取换算系数）
            errCode = NativeMethods.LJX8IF_GetZUnitSimpleArray(deviceId, ref zUnit);
            if (errCode != 0 || zUnit == 0)
            {
                LogManager.Error.WriteLog($"获取换算系数失败。Code:{errCode}");
                throw new Exception("获取换算系数失败，未开启3D相机高速通讯。");
            }

            //Start HighSpeed
            errCode = NativeMethods.LJX8IF_StartHighSpeedDataCommunication(deviceId);
            LogManager.Info.WriteLog(@"[开始3D相机高速通讯]"+errCode);

            //StartMeasure(Batch Start)
            // 外部触发

            //---------------------------------------------------------------------
            //  Organize parameters related to acquired image 
            //---------------------------------------------------------------------
            //getParam.LuminanceEnabled = profileInfo.byLuminanceOutput;
            //getParam.XPointNum = profileInfo.nProfileDataCount;
            //// _getParam(lDeviceId).YLineNumAcquired : This parameter is unknown at this stage. Set later in "CallBack" function.
            //getParam.XPitchUm = profileInfo.lXPitch / 100.0f;
            //getParam.YPitchUm = cameraInfo.Connection.YPitchUm;
            //getParam.ZPitchUm = zUnit / 100.0f;

            //return getParam;
        }

        public static void StopHighSpeedComunication(int deviceId)
        {
            int errCode;

            //Stop HighSpeed
            errCode = NativeMethods.LJX8IF_StopHighSpeedDataCommunication(deviceId);
            LogManager.Info.WriteLog(@"[停止3D相机高速通讯]"+errCode);
        }
       
        /// <summary>
        /// 把数据拷贝出来
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        /// <param name="length"></param>
        public static void CopyUShort(IntPtr source, ushort[] destination, int length)
        {
            var gch = GCHandle.Alloc(destination, GCHandleType.Pinned);
            try
            {
                var ptr = Marshal.UnsafeAddrOfPinnedArrayElement(destination, 0);
                var bytesToCopy = Marshal.SizeOf(destination[0]) * length;

               CopyMemory(ptr, source, (UIntPtr)bytesToCopy);
            }
            finally
            {
                gch.Free();
            }
        }

        #region 非托管内存管理
        /// <summary>
        /// 从内存中拷贝数据
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        /// <param name="length"></param>
        /// <summary>
        /// 把数据拷贝到另一个地址
        /// </summary>
        /// <param name="destination"></param>
        /// <param name="source"></param>
        /// <param name="length"></param>
        [DllImport("kernel32.dll", SetLastError = false)]
        public static extern void CopyMemory(IntPtr destination, IntPtr source, UIntPtr length);

        
        #endregion 非托管内存管理
    }

}
