using Lmi3d.GoSdk;
using Lmi3d.GoSdk.Messages;
using Lmi3d.Zen;
using Lmi3d.Zen.Io;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GoLMI
{
    public class DataContext
    {
        public double xResolution;
        public double yResolution;
        public double zResolution;
        public double xOffset;
        public double yOffset;
        public double zOffset;
        public uint serialNumber;
    }

    public struct GoPoints
    {
        public Int16 x;
        public Int16 y;
        public Int16 z;
    }

    public struct SurfacePoint
    {
        public double x;
        public double y;
        public double z;
    }
    public struct data
    {
        public int width;
        public int length;
        public List<short> ranges;
    }

    /// <summary>
    /// 灰度图数据
    /// </summary>
    public struct GrayImgStruct
    {
        public int width;
        public int height;
        public byte[] data;
    }


    public class Lmi3dGo
    {
        public EventHandler<GrayImgStruct> CameraBmpHandler;
        public EventHandler<data> CameraTiffHandler;
        public EventHandler<IntPtr> CameraPlyHandler;

        public string SENSOR_IP = "192.168.1.10";
        GoSystem system;
        GoSensor sensor;//定义类型为GoSensor类型的变量sensor
        private int serialNumbers = 0;

        /// <summary>
        /// 当前图片序号
        /// </summary>
        private int _currentImgNum = 0;

        /// <summary>
        /// 当前图片序号
        /// </summary>
        public int CurrentImgNum
        {
            get
            {
                return _currentImgNum;
            }
        }
        public void LMITrigger()
        {
            try
            {
                sensor.Trigger();
            }
            catch (Exception)
            {
                throw new Exception($"LMI相机 IP:{SENSOR_IP},触发失败");
            }
        }
        /// <summary>
        /// 重置图片序号为0
        /// </summary>
        public void ResetImgNum()
        {
            _currentImgNum = 0;
        }
      
        public void GocatorSensorConnect()
        {
            try
            {
                KApiLib.Construct(); //初始化
                GoSdkLib.Construct();
                system = new GoSystem();//构建新系统
            }
            catch (Exception ex)
            {
                throw new Exception($"LMI 3D初始化失败:{ex.Message}");
            }
            try
            {
                KIpAddress ipAddress = KIpAddress.Parse(SENSOR_IP); //定义类型为KIpAddress的变量ipAddress并赋值

                // Connect to sensor and set data handler
                sensor = system.FindSensorByIpAddress(ipAddress);//通过IP找到Gocator Sensor
                sensor.Connect();//连接Gocator Sensor
                GoSetup setup = sensor.Setup;//定义类型为GoSetup的变量setup
                setup.ScanMode = GoMode.Surface;     //Sensor扫描模式有三种：影像，轮廓和点云，设置为点云模式

                GoDataSet dataSet = new GoDataSet();   //定义类型为GoDataSet的变量dataSet
                system.EnableData(true);          //数据通道使能

                system.SetDataHandler(onData); //回调接受数据
                // Start the sensor/system. After this call, the GoSDK library
                // will start receiving data from the sensor. The data handler
                // function will be called by the SDK in a separate thread
                // asynchonously.
                sensor.Start();

                system.Start();

            }
            catch (Exception ex)
            {
                if (serialNumbers < 3)
                {
                    Thread.Sleep(500);
                    serialNumbers++;
                    GocatorSensorClose();
                    GocatorSensorConnect();
                }
                else
                {
                    throw new Exception($"打开LMI 3D相机 失败,相机序IP是{SENSOR_IP}，第{serialNumbers + 1}次尝试。");
                }
               
            }
        }
        public void GocatorSensorClose()
        {
            try
            {
                if (system != null)
                {
                    //system.ClearData();
                    system.Refresh();
                    system.Stop();
                    system.Disconnect();
                }
                if (sensor != null)
                {
                    //sensor.Stop();
                    sensor.Disconnect();
                }
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }
        public void LoadModel(string name)
        {
            try
            {
                if (sensor != null)
                {
                    sensor.CopyFile("_live.job",$"{name}.job" );
                    sensor.Flush();
                }
            }
            catch (Exception)
            {
                throw new Exception($"LMI3D相机{SENSOR_IP}切换作业失败");
            }
        }

        // Data callback function
        // This function is called from a separate thread spawned by the GoSDK library.
        // Processing within this function should be minimal.
        public void onData(KObject data)
        {
            try
            {
                _currentImgNum++;
                Console.WriteLine($"收到3D图片第{_currentImgNum}张");
                GoDataSet dataSet = (GoDataSet)data;
                SurfaceI_ntensity(dataSet);

               // SurfaceI_UniformSurface(dataSet);
                //test(dataSet);

            }
            catch (Exception)
            {
                throw new Exception();
            }
            // Refer to example ReceiveRange, ReceiveProfile, ReceiveMeasurement and ReceiveWholePart on how to receive data
        }


        private void ShowData(GoDataSet dataSet)
        {
            dataSet = system.ReceiveData(30000000);
            DataContext context = new DataContext();
            for (UInt32 i = 0; i < dataSet.Count; i++)
            {
                GoDataMsg dataObj = (GoDataMsg)dataSet.Get(i);
                switch (dataObj.MessageType)
                {
                    case GoDataMessageType.Stamp:
                        {
                            GoStampMsg stampMsg = (GoStampMsg)dataObj;
                            for (UInt32 j = 0; j < stampMsg.Count; j++)
                            {
                                GoStamp stamp = stampMsg.Get(j);
                                Console.WriteLine("Frame Index = {0}", stamp.FrameIndex);
                                Console.WriteLine("Time Stamp = {0}", stamp.Timestamp);
                                Console.WriteLine("Encoder Value = {0}", stamp.Encoder);
                            }
                        }
                        break;
                    case GoDataMessageType.UniformSurface:
                        {
                            GoUniformSurfaceMsg surfaceMsg = (GoUniformSurfaceMsg)dataObj;
                            long width = surfaceMsg.Width;
                            long length = surfaceMsg.Length;
                            long bufferSize = width * length;
                            IntPtr bufferPointer = surfaceMsg.Data;

                            Console.WriteLine("Uniform Surface received:");
                            Console.WriteLine(" Buffer width: {0}", width);
                            Console.WriteLine(" Buffer length: {0}", length);

                            short[] ranges = new short[bufferSize];
                            Marshal.Copy(bufferPointer, ranges, 0, ranges.Length);

                        }
                        break;
                    case GoDataMessageType.SurfacePointCloud:
                        {
                            GoSurfacePointCloudMsg surfaceMsg = (GoSurfacePointCloudMsg)dataObj;
                            context.xResolution = (double)surfaceMsg.XResolution / 1000000;
                            context.yResolution = (double)surfaceMsg.YResolution / 1000000;
                            context.zResolution = (double)surfaceMsg.ZResolution / 1000000;
                            context.xOffset = (double)surfaceMsg.XOffset / 1000;
                            context.yOffset = (double)surfaceMsg.YOffset / 1000;
                            context.zOffset = (double)surfaceMsg.ZOffset / 1000;
                            long surfacePointCount = surfaceMsg.Width * surfaceMsg.Length;
                            Console.WriteLine("Surface Point Cloud received:");
                            Console.WriteLine(" Buffer width: {0}", surfaceMsg.Width);
                            Console.WriteLine(" Buffer length: {0}", surfaceMsg.Length);
                            GoPoints[] points = new GoPoints[surfacePointCount];
                            SurfacePoint[] surfaceBuffer = new SurfacePoint[surfacePointCount];
                            int structSize = Marshal.SizeOf(typeof(GoPoints));
                            IntPtr pointsPtr = surfaceMsg.Data;
                            for (UInt32 array = 0; array < surfacePointCount; ++array)
                            {
                                IntPtr incPtr = new IntPtr(pointsPtr.ToInt64() + array * structSize);
                                points[array] = (GoPoints)Marshal.PtrToStructure(incPtr, typeof(GoPoints));
                            }
                            for (UInt32 arrayIndex = 0; arrayIndex < surfacePointCount; ++arrayIndex)
                            {
                                if (points[arrayIndex].x != -32768)
                                {
                                    surfaceBuffer[arrayIndex].x = context.xOffset + context.xResolution * points[arrayIndex].x;
                                    surfaceBuffer[arrayIndex].y = context.yOffset + context.yResolution * points[arrayIndex].y;
                                    surfaceBuffer[arrayIndex].z = context.zOffset + context.zResolution * points[arrayIndex].z;
                                }
                                else
                                {
                                    surfaceBuffer[arrayIndex].x = -32768;
                                    surfaceBuffer[arrayIndex].y = -32768;
                                    surfaceBuffer[arrayIndex].z = -32768;
                                }
                            }

                        }
                        break;
                    case GoDataMessageType.SurfaceIntensity:
                        {
                            GoSurfaceIntensityMsg surfaceMsg = (GoSurfaceIntensityMsg)dataObj;
                            long width = surfaceMsg.Width;
                            long length = surfaceMsg.Length;
                            long bufferSize = width * length;
                            IntPtr bufferPointeri = surfaceMsg.Data;

                            Console.WriteLine("Surface Intensity received:");
                            Console.WriteLine(" Buffer width: {0}", width);
                            Console.WriteLine(" Buffer length: {0}", length);
                            byte[] ranges = new byte[bufferSize];
                            Marshal.Copy(bufferPointeri, ranges, 0, ranges.Length);
                        }
                        break;
                }
            }
        }
        /// <summary>
        /// 均匀曲面  深度图
        /// </summary>
        /// <param name="dataSet"></param>
        public void SurfaceI_ntensity(GoDataSet dataSet)
        {
            try
            {
                for (UInt32 i = 0; i < dataSet.Count; i++)
                {
                    GoDataMsg dataObj = (GoDataMsg)dataSet.Get(i);
                    if (dataObj.MessageType == GoDataMessageType.Surface)
                    {
                        GoUniformSurfaceMsg surfaceMsg = (GoUniformSurfaceMsg)dataObj;
                        long width = surfaceMsg.Width;
                        long length = surfaceMsg.Length;
                        long bufferSize = width * length;
                        IntPtr bufferPointer = surfaceMsg.Data;

                        Console.WriteLine("Uniform Surface received:");
                        Console.WriteLine(" Buffer width: {0}", width);
                        Console.WriteLine(" Buffer length: {0}", length);

                        short[] ranges = new short[bufferSize];
                        Marshal.Copy(bufferPointer, ranges, 0, ranges.Length);
                        if (CameraTiffHandler != null)
                        {
                            var data = new data()
                            {
                                width = (int)width,
                                length = (int)length,
                                ranges = ranges.ToList()
                            };
                            CameraTiffHandler(this, data);
                        }
                    }
                    else if (dataObj.MessageType == GoDataMessageType.SurfaceIntensity)
                    {
                        GoSurfaceIntensityMsg surfaceMsg = (GoSurfaceIntensityMsg)dataObj;
                        long width = surfaceMsg.Width;
                        long length = surfaceMsg.Length;
                        long bufferSize = width * length;
                        IntPtr bufferPointeri = surfaceMsg.Data;

                        Console.WriteLine("Surface Intensity received:");
                        Console.WriteLine(" Buffer width: {0}", width);
                        Console.WriteLine(" Buffer length: {0}", length);
                        byte[] ranges = new byte[bufferSize];
                        Marshal.Copy(bufferPointeri, ranges, 0, ranges.Length);

                        if (CameraBmpHandler != null)
                        {
                            var data = new GrayImgStruct()
                            {
                                width = (int)width,
                                height = (int)length,
                                data = ranges
                            };
                            CameraBmpHandler(this, data);
                        }
                    }
                }
            }
            catch (Exception EX)
            {
                throw new Exception($"UniformSurface 均匀曲面:{EX}");
            }
        }

        /// <summary>
        /// 点云数据
        /// </summary>
        /// <param name="dataSet"></param>
        public void SurfaceI_PointCloud(GoDataSet dataSet)
        {
            try
            {
                DataContext context = new DataContext();
                for (UInt32 i = 0; i < dataSet.Count; i++)
                {
                    GoDataMsg dataObj = (GoDataMsg)dataSet.Get(i);
                    if (dataObj.MessageType == GoDataMessageType.SurfacePointCloud)
                    {
                        GoSurfacePointCloudMsg surfaceMsg = (GoSurfacePointCloudMsg)dataObj;
                        context.xResolution = (double)surfaceMsg.XResolution / 1000000;
                        context.yResolution = (double)surfaceMsg.YResolution / 1000000;
                        context.zResolution = (double)surfaceMsg.ZResolution / 1000000;
                        context.xOffset = (double)surfaceMsg.XOffset / 1000;
                        context.yOffset = (double)surfaceMsg.YOffset / 1000;
                        context.zOffset = (double)surfaceMsg.ZOffset / 1000;
                        long surfacePointCount = surfaceMsg.Width * surfaceMsg.Length;
                        Console.WriteLine("Surface Point Cloud received:");
                        Console.WriteLine(" Buffer width: {0}", surfaceMsg.Width);
                        Console.WriteLine(" Buffer length: {0}", surfaceMsg.Length);
                        GoPoints[] points = new GoPoints[surfacePointCount];
                        SurfacePoint[] surfaceBuffer = new SurfacePoint[surfacePointCount];
                        int structSize = Marshal.SizeOf(typeof(GoPoints));
                        IntPtr pointsPtr = surfaceMsg.Data;
                        for (UInt32 array = 0; array < surfacePointCount; ++array)
                        {
                            IntPtr incPtr = new IntPtr(pointsPtr.ToInt64() + array * structSize);
                            points[array] = (GoPoints)Marshal.PtrToStructure(incPtr, typeof(GoPoints));
                        }
                        for (UInt32 arrayIndex = 0; arrayIndex < surfacePointCount; ++arrayIndex)
                        {
                            if (points[arrayIndex].x != -32768)
                            {
                                surfaceBuffer[arrayIndex].x = context.xOffset + context.xResolution * points[arrayIndex].x;
                                surfaceBuffer[arrayIndex].y = context.yOffset + context.yResolution * points[arrayIndex].y;
                                surfaceBuffer[arrayIndex].z = context.zOffset + context.zResolution * points[arrayIndex].z;
                            }
                            else
                            {
                                surfaceBuffer[arrayIndex].x = -32768;
                                surfaceBuffer[arrayIndex].y = -32768;
                                surfaceBuffer[arrayIndex].z = -32768;
                            }
                        }
                    }
                }
            }
            catch (Exception EX)
            {
                throw new Exception($"SurfacePointCloud 点云数据：{EX}");
            }
        }

        public void SaveImageBmp(string savePath, IntPtr intPtr)
        {
            try
            {
                Bitmap bitmap = Image.FromHbitmap(intPtr);
                bitmap.Save(savePath, ImageFormat.Bmp);
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }
        public void SaveImageTiff(string savePath, IntPtr intPtr)
        {
            try
            {
                Bitmap bitmap = Image.FromHbitmap(intPtr);
                bitmap.Save(savePath, ImageFormat.Tiff);
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }

        public void Save(string savePath, List<ushort> image, int lines, int width)
        {
            using (FileStream stream = new FileStream(savePath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                WriteTiffHeader(stream, (uint)lines, (uint)width);
                writer.Write(image.SelectMany(BitConverter.GetBytes).ToArray());
            }
        }

        private void WriteTiffHeader(Stream stream, uint lines, uint width)
        {
            // <header(8)> + <tag count(2)> + <tag(12)>*11 + <next IFD(4)> + <resolution unit(8)>*2
            const uint stripOffset = 162;

            stream.Position = 0;
            // Header (little endian)
            stream.Write(new byte[] { 0x49, 0x49, 0x2A, 0x00, 0x08, 0x00, 0x00, 0x00 }, 0, 8);

            // Tag count
            stream.Write(new byte[] { 0x0B, 0x00 }, 0, 2);

            // Image Width
            WriteTiffTag(stream, 0x0100, 3, 1, width);

            // Image Length
            WriteTiffTag(stream, 0x0101, 3, 1, lines);

            // Bits per sample
            WriteTiffTag(stream, 0x0102, 3, 1, 16);

            // Compression (no compression)
            WriteTiffTag(stream, 0x0103, 3, 1, 1);

            // Photometric interpretation (white mode & monochrome)
            WriteTiffTag(stream, 0x0106, 3, 1, 1);

            // Strip offsets
            WriteTiffTag(stream, 0x0111, 3, 1, stripOffset);

            // Rows per strip
            WriteTiffTag(stream, 0x0116, 3, 1, lines);

            // strip byte counts
            WriteTiffTag(stream, 0x0117, 4, 1, width * lines * 2);

            // X resolution address
            WriteTiffTag(stream, 0x011A, 5, 1, stripOffset - 16);

            // Y resolution address
            WriteTiffTag(stream, 0x011B, 5, 1, stripOffset - 8);

            // Resolution unit (inch)
            WriteTiffTag(stream, 0x0128, 3, 1, 2);

            // Next IFD
            stream.Write(BitConverter.GetBytes(0), 0, 4);

            // X resolution and Y resolution
            stream.Write(BitConverter.GetBytes(96), 0, 4);
            stream.Write(BitConverter.GetBytes(1), 0, 4);
            stream.Write(BitConverter.GetBytes(96), 0, 4);
            stream.Write(BitConverter.GetBytes(1), 0, 4);
        }

        private void WriteTiffTag(Stream stream, ushort kind, ushort dataType, uint dataSize, uint data)
        {
            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes(kind));
            list.AddRange(BitConverter.GetBytes(dataType));
            list.AddRange(BitConverter.GetBytes(dataSize));
            list.AddRange(BitConverter.GetBytes(data));
            byte[] tag = list.ToArray();
            stream.Write(tag, 0, tag.Length);
        }
    }
}
