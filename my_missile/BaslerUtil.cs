using Basler.Pylon;
using System;
using Easson.Helper;
using HKING.Logs.Manager;
using HalconDotNet;
using System.Threading;
using System.Collections.Generic;

namespace Easson.Helper
{
    public class BaslerUtil
    {
        public bool CanGrab = true;
        private Camera _camera;
        public EventHandler<HObject> CallbackDrawingHander;
        public EventHandler<IGrabResult> CallbackSDKHander;

        /// <summary>
        /// 拍照计数
        /// </summary>
        private int _GrabCount;

        /// <summary>
        /// 拍照计数
        /// </summary>
        public int GrabCount
        {
            get
            {
                return _GrabCount;
            }
        }
        public void TriggerOnce()
        {
            if(_camera != null)
            {
                _camera.ExecuteSoftwareTrigger();
            }
        }

        public bool IsGrabbing
        {
            get
            {
                return _camera.StreamGrabber.IsGrabbing;
            }
        }
        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="serialNumbers">相机序列号</param>
        /// <param name="retry">尝试次数</param>
        /// <returns></returns>
        public bool OpenCamera(string serialNumbers, int retry = 0)
        {
            try
            {
                _camera = new Camera(serialNumbers);
                // 设置相机动作为软触发
                //增加心跳时间设置 wanghui

                _camera.CameraOpened += Configuration.SoftwareTrigger;

                _camera.StreamGrabber.ImageGrabbed += OnImageGrabbed;


                // 打开相机连接
                if (!_camera.IsOpen)
                {
                    _camera.Open();
                }
                _camera.Parameters[PLGigECamera.GevHeartbeatTimeout].SetValue(3000);

                // 开启采集
                _camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
                LogManager.Info.WriteLog($"Basler相机：{serialNumbers}已连接。");

                return true;
            }
            catch (Exception ex)
            {
                LogManager.Fatal.WriteLog($"打开Basler相机失败,相机序列号是{serialNumbers}，第{retry + 1}次尝试。原因：{ex.Message}");

                // 再次尝试

                return false;
            }
        }

        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <param name="camera"></param>
        public  void CloseCamera()
        {
            try
            {
                if (_camera!=null)
                {
                    _camera.Close();
                    _camera.Dispose();
                }
            }   
            catch (Exception ex)
            {
                 LogManager.Fatal.WriteLog("关闭相机失败。");
                LogManager.Fatal.WriteLog(ex.Message);
            }
        }

        public void SetexposureTime(float exposureTime, bool cameraStatus)
        {
            try
            {
                if (cameraStatus)
                {
                    // 设置exposure time（GIGE）
                    //Camera.Parameters[Camera]
                    var minExposureTime = _camera.Parameters[PLCamera.ExposureTimeRaw].GetMinimum();
                    var maxExposureTime = _camera.Parameters[PLCamera.ExposureTimeRaw].GetMaximum();
                    var stepExposureTime = _camera.Parameters[PLCamera.ExposureTimeRaw].GetIncrement();
                    var valueExposureTime = Convert.ToInt64(exposureTime);
                    if (valueExposureTime < minExposureTime)
                    {
                        valueExposureTime = minExposureTime;
                    }
                    else if (valueExposureTime > maxExposureTime)
                    {
                        valueExposureTime = maxExposureTime;
                    }
                    else
                    {
                        valueExposureTime = minExposureTime + ((valueExposureTime - minExposureTime) / stepExposureTime * stepExposureTime);
                    }
                    _camera.Parameters[PLCamera.ExposureTimeRaw].SetValue(valueExposureTime);
                }
            }
            catch (Exception ex)
            {
                LogManager.Fatal.WriteLog($"设置Basler相机曝光失败，原因：{ex.Message}");
            }
        }
        /// <summary>
        /// Basler采图
        /// </summary>
        /// <param name="camera">相机对象</param>
        /// <param name="imagePath">保存图片路径</param>
        /// <returns>图片保存路径</returns>
        public void TakePhoto()
        {
            try
            {
                // 开始采集(采集一次)
                _camera.StreamGrabber.Start(1);
                // 采集中状态(采集一次)
                try
                {
                    while (_camera.StreamGrabber.IsGrabbing)
                    {
                        // 最长等待1秒响应采集
                        if (_camera.WaitForFrameTriggerReady(1000, TimeoutHandling.ThrowException))
                        {
                            // 软触发拍照
                            _camera.ExecuteSoftwareTrigger();
                        }
                        // 最长等待5秒来获取采集结果
                        var grabResult = _camera.StreamGrabber.RetrieveResult(5000, TimeoutHandling.ThrowException);
                        using (grabResult)
                        {
                            // 成功获取到照片
                            if (grabResult.GrabSucceeded)
                            {
                                byte[] buffer = grabResult.PixelData as byte[];
                                if (CallbackDrawingHander != null)
                                {
                                    HOperatorSet.GenImage1(out HObject _image, "byte", grabResult.Width, grabResult.Height, (HTuple)grabResult.PixelDataPointer);
                                    CallbackDrawingHander(this, _image);
                                    _image.Dispose();
                                }
                                //ImagePersistence.Save(ImageFileFormat.Bmp, imagePath, grabResult);
                            }
                            else
                            {
                                LogManager.Error.WriteLog($"BASLER相机取图失败，结果是:{grabResult.ErrorCode} {grabResult.ErrorDescription}。");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 如果不处理，PLC状态没有更新，会再次尝试
                    LogManager.Error.WriteLog($"BASLER相机采图出错，原因是：{ex.Message}。");
                }
                // 停止采集
                _camera.StreamGrabber.Stop();
            }
            catch (Exception outEx)
            {
                // 如果不处理，PLC状态没有更新，会再次尝试 
                LogManager.Error.WriteLog($"BASLER相机采图出错，原因是：{outEx.Message}。");
            }
        }

        /// <summary>
        /// Basler采图
        /// </summary>
        /// <param name="camera">相机对象</param>
        /// <param name="gain">增益</param>
        /// <param name="exposureTime">曝光时间</param>
        /// <param name="imagePath">保存图片路径</param>
        /// <returns>图片保存路径</returns>
        public static void TakePhoto(Camera camera, float exposureTime, string imagePath)
        {
            try
            {

                // 设置exposure time（GIGE）
                var minExposureTime = camera.Parameters[PLCamera.ExposureTimeRaw].GetMinimum();
                var maxExposureTime = camera.Parameters[PLCamera.ExposureTimeRaw].GetMaximum();
                var stepExposureTime = camera.Parameters[PLCamera.ExposureTimeRaw].GetIncrement();
                var valueExposureTime = Convert.ToInt64(exposureTime);
                if (valueExposureTime < minExposureTime)
                {
                    valueExposureTime = minExposureTime;
                }
                else if (valueExposureTime > maxExposureTime)
                {
                    valueExposureTime = maxExposureTime;
                }
                else
                {
                    valueExposureTime = minExposureTime + ((valueExposureTime - minExposureTime) / stepExposureTime * stepExposureTime);
                }
                camera.Parameters[PLCamera.ExposureTimeRaw].SetValue(valueExposureTime);

                // 开始采集(采集一次)
                camera.StreamGrabber.Start(1);

                // 采集中状态(采集一次)
                try
                {
                    while (camera.StreamGrabber.IsGrabbing)
                    {
                        // 最长等待1秒响应采集
                        if (camera.WaitForFrameTriggerReady(1000, TimeoutHandling.ThrowException))
                        {
                            // 软触发拍照
                            camera.ExecuteSoftwareTrigger();
                        }
                        // 最长等待5秒来获取采集结果
                        IGrabResult grabResult = camera.StreamGrabber.RetrieveResult(5000, TimeoutHandling.ThrowException);
                        using (grabResult)
                        {
                            // 成功获取到照片
                            if (grabResult.GrabSucceeded)
                            {
                                ImagePersistence.Save(ImageFileFormat.Bmp, imagePath, grabResult);
                            }
                            else
                            {
                                LogManager.Error.WriteLog($"BASLER相机取图失败，结果是:{grabResult.ErrorCode} {grabResult.ErrorDescription}。");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 如果不处理，PLC状态没有更新，会再次尝试
                    LogManager.Error.WriteLog($"BASLER相机采图出错，原因是：{ex.Message}。");

                }

                // 停止采集
                camera.StreamGrabber.Stop();
            }
            catch (Exception outEx)
            {
                // 如果不处理，PLC状态没有更新，会再次尝试 
                LogManager.Error.WriteLog($"BASLER相机采图出错，原因是：{outEx.Message}。");
            }
        }
        /// <summary>
        /// 设置相机增益
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="gain"></param>
        public void SetGain( float gain)
        {
            try
            {
                // 设置gain（GIGE）
                var minGain = _camera.Parameters[PLCamera.GainRaw].GetMinimum();
                var maxGain = _camera.Parameters[PLCamera.GainRaw].GetMaximum();
                var stepGain = _camera.Parameters[PLCamera.GainRaw].GetIncrement();
                var valueGain = Convert.ToInt64(gain);
                if (valueGain < minGain)
                {
                    valueGain = minGain;
                }
                else if (valueGain > maxGain)
                {
                    valueGain = maxGain;
                }
                else
                {
                    valueGain = minGain + ((valueGain - minGain) / stepGain * stepGain);
                }
                _camera.Parameters[PLCamera.GainRaw].SetValue(valueGain);
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"BASLER相机增益设置出错，原因是：{ex.Message}。");
            }

        }

        /// <summary>
        /// 设置相机曝光时间
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="exposureTime"></param>
        public void SetExposureTime(float exposureTime)
        {
            try
            {
                if (_camera==null)
                {
                    throw new Exception("2D相机曝光设置失败");
                    return;
                }
                // 设置exposure time（GIGE）
                var minExposureTime = _camera.Parameters[PLCamera.ExposureTimeRaw].GetMinimum();
                var maxExposureTime = _camera.Parameters[PLCamera.ExposureTimeRaw].GetMaximum();
                var stepExposureTime = _camera.Parameters[PLCamera.ExposureTimeRaw].GetIncrement();
                var valueExposureTime = Convert.ToInt64(exposureTime);
                if (valueExposureTime < minExposureTime)
                {
                    valueExposureTime = minExposureTime;
                }
                else if (valueExposureTime > maxExposureTime)
                {
                    valueExposureTime = maxExposureTime;
                }
                else
                {
                    valueExposureTime = minExposureTime + ((valueExposureTime - minExposureTime) / stepExposureTime * stepExposureTime);
                }
                _camera.Parameters[PLCamera.ExposureTimeRaw].SetValue(valueExposureTime);
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"BASLER相机曝光时间设置出错，原因是：{ex.Message}。");
            }

        }


        #region 硬触发
        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="serialNumber">相机序列号</param>
        /// <param name="gain">增益</param>
        /// <param name="exposureTime">曝光时间</param>
        /// <returns></returns>
        public void OpenCameraByLineMode(string serialNumber, float gain, float exposureTime)
        {
            try
            {
                 _camera = new Camera(serialNumber);

                // 绑定取图回调时间
                _camera.StreamGrabber.ImageGrabbed += OnImageGrabbed;

                // 设置相机动作为软触发
                //camera.CameraOpened += Configuration.AcquireContinuous;

                // 打开相机连接
                _camera.Open();

                _camera.Parameters[PLCamera.GevHeartbeatTimeout].SetValue(3000);
                // _camera.Parameters[PLCamera.ExposureMode].SetValue(PLCamera.ExposureMode.TriggerControlled);
                // 触发器选择器 帧开始
                _camera.Parameters[PLCamera.TriggerSelector].SetValue(PLCamera.TriggerSelector.FrameStart);
                // 打开触发模式
                _camera.Parameters[PLCamera.TriggerMode].SetValue(PLCamera.TriggerMode.On);
                // 设置触发源是line1
                _camera.Parameters[PLCamera.TriggerSource].SetValue(PLCamera.TriggerSource.Line1);
                // 设置增益
                SetGain(gain);
                // 设置曝光时间
                SetExposureTime( exposureTime);

                // 开启采集
                _camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
                LogManager.Info.WriteLog($"Basler相机：{serialNumber}已连接。");

            }
            catch (Exception ex)
            {
                LogManager.Fatal.WriteLog($"打开Basler相机{serialNumber}出错,错误内容：{ex.Message}");
            }
        }
        /// <summary>
        /// 取图回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnImageGrabbed(object sender, ImageGrabbedEventArgs e)
        {

            // 成功获取到照片
            if (e.GrabResult.GrabSucceeded )
            {
                _GrabCount++;
                byte[] buffer = e.GrabResult.PixelData as byte[];
                if(CallbackSDKHander != null)
                {
                    CallbackSDKHander(this, e.GrabResult);
                }
                if (CallbackDrawingHander != null)
                {
                    HOperatorSet.GenImage1(out HObject _image, "byte", e.GrabResult.Width, e.GrabResult.Height, (HTuple)e.GrabResult.PixelDataPointer);
                    //HOperatorSet.WriteImage(_image, ".hobj", 0, "D:/tmp/test");
                    CallbackDrawingHander(this, _image);
                    //_image.Dispose();
                }
                //ImagePersistence.Save(ImageFileFormat.Bmp, imagePath, grabResult);
            }
            else
            {
                LogManager.Error.WriteLog($"BASLER相机取图失败，结果是:{e.GrabResult.ErrorCode} {e.GrabResult.ErrorDescription}。");
            }
        }

        #endregion

        #region 硬触发
        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="serialNumber">相机序列号</param>
        /// <param name="gain">增益</param>
        /// <param name="exposureTime">曝光时间</param>
        /// <returns></returns>
        public void OpenCameraByLineMode( float gain, float exposureTime)
        {
            try
            {
                _camera = new Camera();
                // 绑定取图回调时间
                _camera.StreamGrabber.ImageGrabbed += OnImageGrabbed;

                // 设置相机动作为软触发
                //camera.CameraOpened += Configuration.AcquireContinuous;

                // 打开相机连接
                _camera.Open();

                _camera.Parameters[PLCamera.GevHeartbeatTimeout].SetValue(3000);
                // _camera.Parameters[PLCamera.ExposureMode].SetValue(PLCamera.ExposureMode.TriggerControlled);
                // 触发器选择器 帧开始
                _camera.Parameters[PLCamera.TriggerSelector].SetValue(PLCamera.TriggerSelector.FrameStart);
                // 打开触发模式
                _camera.Parameters[PLCamera.TriggerMode].SetValue(PLCamera.TriggerMode.On);
                // 设置触发源是line1
                _camera.Parameters[PLCamera.TriggerSource].SetValue(PLCamera.TriggerSource.Line1);
                // 设置增益
                SetGain(gain);
                // 设置曝光时间
                SetExposureTime(exposureTime);

                // 开启采集
                _camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
                LogManager.Info.WriteLog($"Basler相机：已连接。");

            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"打开Basler相机出错,错误内容：{ex.Message}");
            }
        }
        #endregion
        public string UserID { get { return userID; } }
        public string userID = string.Empty;
        /// <summary>
        /// 根据相机UserID实例化相机
        /// </summary>
        /// <param name="UserID"></param>
        public bool BaslerCameraInit(string userID)
        {
            try
            {
                // 枚举相机列表
                List<ICameraInfo> allCameraInfos = CameraFinder.Enumerate(userID);
                foreach (ICameraInfo cameraInfo in allCameraInfos)
                {
                    if (userID == cameraInfo[CameraInfoKey.UserDefinedName])
                    {
                        this.userID = userID;
                        _camera = new Camera(userID);
                    }
                }
                if (_camera == null)
                {
                    //NotifyG.Error("未识别到UserID为“" + UserID + "”的相机！");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //NotifyG.Error(ex.ToString());
            }
        }
       

    }
}
