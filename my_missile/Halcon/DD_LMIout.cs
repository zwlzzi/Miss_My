using HalconDotNet;
using HKING.Logs.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Halcon
{
  public  class DD_LMIout
    {
        public event EventHandler<HObject> GrayscaleImageHander;
        public event EventHandler<HObject> DepthmapImageHander;
        public string CameraIP = "192.168.1.10";
        public HTuple hv_AcqHandle = new HTuple();
        public void CameraConnect()
        {
            try
            {
                hv_AcqHandle.Dispose();
                HOperatorSet.OpenFramegrabber("GenICamTL", 0, 0, 0, 0, 0, 0, "progressive",
                    16, "rgb", -1, "false", "default", CameraIP, 0, -1, out hv_AcqHandle);
                
            }
            catch (HalconException ex)
            {
                LogManager.Fatal.WriteLog($"LMI3D相机{CameraIP}连接失败,错误原因：{ex}");
            }
        }
        public void Close()
        {
            try
            {
                HOperatorSet.CloseFramegrabber(hv_AcqHandle);
            }
            catch (HalconException ex)
            {
                LogManager.Fatal.WriteLog($"LMI3D相机{CameraIP} 关闭失败,错误原因：{ex}");
            }
        }
        public void GetImage()
        {
            Task.Run(() =>
            {
                try
                {
                    HObject ho_Image = new HObject();
                    //从指定的图像采集设备开始异步抓取。
                    HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                    HTuple hv_availableFlag = 0;
                    while (hv_availableFlag.I == 0)
                    {
                        HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "image_available", out hv_availableFlag);
                        if (hv_availableFlag != 0)
                        {
                            HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle, -1);
                        }
                        HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle, -1);

                        HOperatorSet.AccessChannel(ho_Image, out HObject img1, 1);
                        HOperatorSet.AccessChannel(ho_Image, out HObject img2, 2);
                        if (GrayscaleImageHander != null)
                        {
                            GrayscaleImageHander(this, img1);
                        }
                        if (DepthmapImageHander != null)
                        {
                            DepthmapImageHander(this, img2);
                        }
                    }
                }
                catch (HalconException ex)
                {
                    LogManager.Fatal.WriteLog($"LMI3D相机{CameraIP} 取图失败,错误原因：{ex}");
                }
            });
        }


        #region MyRegion

        
        // Procedures 
        public void fit_plane_v10_3d(HObject ho_ImageIn, HObject ho_Regions, out HObject ho_ImageCorrectionOut,
            HTuple hv_PlaneFilterPercent, HTuple hv_bZeroPlane, out HTuple hv_Gamma, out HTuple hv_Exception)
        {




            // Local iconic variables 

            HObject ho_RegionUnion = null, ho_ImageReduced = null;
            HObject ho_Region = null, ho_ImageSurface = null;

            // Local control variables 

            HTuple hv_Min = new HTuple(), hv_Max = new HTuple();
            HTuple hv_Range = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Alpha = new HTuple(), hv_Beta = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Type = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageCorrectionOut);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ImageSurface);
            hv_Gamma = new HTuple();
            hv_Exception = new HTuple();
            try
            {
                try
                {
                    ho_RegionUnion.Dispose();
                    HOperatorSet.Union1(ho_Regions, out ho_RegionUnion);
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_ImageIn, ho_RegionUnion, out ho_ImageReduced
                        );
                    hv_Min.Dispose(); hv_Max.Dispose(); hv_Range.Dispose();
                    HOperatorSet.MinMaxGray(ho_RegionUnion, ho_ImageReduced, hv_PlaneFilterPercent,
                        out hv_Min, out hv_Max, out hv_Range);
                    ho_Region.Dispose();
                    HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, hv_Min, hv_Max);
                    hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.AreaCenter(ho_Region, out hv_Area, out hv_Row, out hv_Column);
                    hv_Alpha.Dispose(); hv_Beta.Dispose(); hv_Gamma.Dispose();
                    HOperatorSet.FitSurfaceFirstOrder(ho_Region, ho_ImageReduced, "tukey", 5,
                        2, out hv_Alpha, out hv_Beta, out hv_Gamma);
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_ImageReduced, out hv_Width, out hv_Height);
                    hv_Type.Dispose();
                    HOperatorSet.GetImageType(ho_ImageIn, out hv_Type);
                    ho_ImageSurface.Dispose();
                    HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageSurface, hv_Type, hv_Alpha,
                        hv_Beta, hv_Gamma, hv_Row, hv_Column, hv_Width, hv_Height);
                    if ((int)(new HTuple((new HTuple(1)).TupleEqual(hv_bZeroPlane))) != 0)
                    {
                        ho_ImageCorrectionOut.Dispose();
                        HOperatorSet.SubImage(ho_ImageIn, ho_ImageSurface, out ho_ImageCorrectionOut,
                            1, 0);
                    }
                    else
                    {
                        ho_ImageCorrectionOut.Dispose();
                        HOperatorSet.SubImage(ho_ImageIn, ho_ImageSurface, out ho_ImageCorrectionOut,
                            1, hv_Gamma);
                    }

                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                }
                ho_RegionUnion.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_ImageSurface.Dispose();

                hv_Min.Dispose();
                hv_Max.Dispose();
                hv_Range.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Alpha.Dispose();
                hv_Beta.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Type.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_RegionUnion.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_ImageSurface.Dispose();

                hv_Min.Dispose();
                hv_Max.Dispose();
                hv_Range.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Alpha.Dispose();
                hv_Beta.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Type.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void free_surface_correction_v10_3d(HObject ho_ImageIn, HObject ho_UpRegion,
            HObject ho_DownRegion, out HObject ho_ImageOut, HTuple hv_SpanWidth, HTuple hv_PlaneFilterPercent,
            HTuple hv_ShakeSuppressMethod, HTuple hv_ShakeSuppressOn, out HTuple hv_Exception)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImagesArray = null, ho_Rectangle1 = null;
            HObject ho_UpRegionIntersection = null, ho_DownRegionIntersection = null;
            HObject ho_ImageReduced1 = null, ho_ImagePart1 = null, ho_UpRegionIntersectionAffineTrans = null;
            HObject ho_DownRegionIntersectionAffineTrans = null, ho_RegionUnion = null;
            HObject ho_ImageCorrectionOut = null, ho_ImageSelected = null;
            HObject ho_ImageLast = null, ho_Imagetile = null, ho_Image = null;

            // Local copy input parameter variables 
            HObject ho_DownRegion_COPY_INP_TMP;
            ho_DownRegion_COPY_INP_TMP = new HObject(ho_DownRegion);
            HObject ho_UpRegion_COPY_INP_TMP;
            ho_UpRegion_COPY_INP_TMP = new HObject(ho_UpRegion);



            // Local control variables 

            HTuple hv_Phi = new HTuple(), hv_Exception1 = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_ForNum = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_MeanArray = new HTuple();
            HTuple hv_MeanDiffArray = new HTuple(), hv_i = new HTuple();
            HTuple hv_HomMat2D = new HTuple(), hv_Area1 = new HTuple();
            HTuple hv_Row3 = new HTuple(), hv_Column3 = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Length1 = new HTuple(), hv_Length2 = new HTuple();
            HTuple hv_Area2 = new HTuple(), hv_Gamma1 = new HTuple();
            HTuple hv_Mean = new HTuple(), hv_MeanDiff = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageOut);
            HOperatorSet.GenEmptyObj(out ho_ImagesArray);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_UpRegionIntersection);
            HOperatorSet.GenEmptyObj(out ho_DownRegionIntersection);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_ImagePart1);
            HOperatorSet.GenEmptyObj(out ho_UpRegionIntersectionAffineTrans);
            HOperatorSet.GenEmptyObj(out ho_DownRegionIntersectionAffineTrans);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_ImageCorrectionOut);
            HOperatorSet.GenEmptyObj(out ho_ImageSelected);
            HOperatorSet.GenEmptyObj(out ho_ImageLast);
            HOperatorSet.GenEmptyObj(out ho_Imagetile);
            HOperatorSet.GenEmptyObj(out ho_Image);
            hv_Exception = new HTuple();
            try
            {
                try
                {
                    //smallest_rectangle2 (UpRegion, Row4, Column4, Phi, Length11, Length12)
                    //smallest_rectangle2 (DownRegion, Row5, Column5, Phi1, Length21, Length22)
                    //get_image_size (ImageIn, Width2, Height2)
                    //if (Length11*2<Width2*0.999)
                    //Exception := '上区域ROI宽度不够'
                    //return ()
                    //endif
                    //if (Length21*2<Width2*0.999)
                    //Exception := '下区域ROI宽度不够'
                    //return ()
                    //endif
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.DilationRectangle1(ho_UpRegion_COPY_INP_TMP, out ExpTmpOutVar_0,
                            100, 1);
                        ho_UpRegion_COPY_INP_TMP.Dispose();
                        ho_UpRegion_COPY_INP_TMP = ExpTmpOutVar_0;
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.DilationRectangle1(ho_DownRegion_COPY_INP_TMP, out ExpTmpOutVar_0,
                            100, 1);
                        ho_DownRegion_COPY_INP_TMP.Dispose();
                        ho_DownRegion_COPY_INP_TMP = ExpTmpOutVar_0;
                    }
                    hv_Exception1.Dispose();
                    hv_Exception1 = new HTuple();
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_ImageIn, out hv_Width, out hv_Height);
                    hv_ForNum.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ForNum = hv_Width / hv_SpanWidth;
                    }
                    ho_ImagesArray.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_ImagesArray);
                    hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                    HOperatorSet.SmallestRectangle1(ho_ImageIn, out hv_Row1, out hv_Column1,
                        out hv_Row2, out hv_Column2);
                    hv_MeanArray.Dispose();
                    hv_MeanArray = new HTuple();
                    hv_MeanDiffArray.Dispose();
                    hv_MeanDiffArray = new HTuple();
                    HTuple end_val22 = hv_ForNum;
                    HTuple step_val22 = 1;
                    for (hv_i = 0; hv_i.Continue(end_val22, step_val22); hv_i = hv_i.TupleAdd(step_val22))
                    {
                        try
                        {

                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_Rectangle1.Dispose();
                                HOperatorSet.GenRectangle2(out ho_Rectangle1, (1.0 * (hv_Row2 - hv_Row1)) / 2.0,
                                    ((1.0 * hv_SpanWidth) / 2.0) + ((1.0 * hv_SpanWidth) * hv_i), (new HTuple(-90)).TupleRad()
                                    , hv_Height / 2, hv_SpanWidth / 2);
                            }

                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_HomMat2D.Dispose();
                                HOperatorSet.VectorAngleToRigid((1.0 * (hv_Row2 - hv_Row1)) / 2.0, ((1.0 * hv_SpanWidth) / 2.0) + ((1.0 * hv_SpanWidth) * hv_i),
                                    0, (1.0 * (hv_Row2 - hv_Row1)) / 2.0, (1.0 * hv_SpanWidth) / 2.0, 0, out hv_HomMat2D);
                            }
                            ho_UpRegionIntersection.Dispose();
                            HOperatorSet.Intersection(ho_Rectangle1, ho_UpRegion_COPY_INP_TMP, out ho_UpRegionIntersection
                                );
                            ho_DownRegionIntersection.Dispose();
                            HOperatorSet.Intersection(ho_Rectangle1, ho_DownRegion_COPY_INP_TMP,
                                out ho_DownRegionIntersection);
                            hv_Area1.Dispose(); hv_Row3.Dispose(); hv_Column3.Dispose();
                            HOperatorSet.AreaCenter(ho_UpRegionIntersection, out hv_Area1, out hv_Row3,
                                out hv_Column3);
                            ho_ImageReduced1.Dispose();
                            HOperatorSet.ReduceDomain(ho_ImageIn, ho_Rectangle1, out ho_ImageReduced1
                                );
                            hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                            HOperatorSet.SmallestRectangle2(ho_ImageReduced1, out hv_Row, out hv_Column,
                                out hv_Phi, out hv_Length1, out hv_Length2);
                            if ((int)(new HTuple(hv_Length1.TupleLess(1))) != 0)
                            {
                                continue;
                            }
                            ho_ImagePart1.Dispose();
                            HOperatorSet.CropDomain(ho_ImageReduced1, out ho_ImagePart1);
                            hv_Area2.Dispose(); hv_Row3.Dispose(); hv_Column3.Dispose();
                            HOperatorSet.AreaCenter(ho_DownRegionIntersection, out hv_Area2, out hv_Row3,
                                out hv_Column3);

                            ho_UpRegionIntersectionAffineTrans.Dispose();
                            HOperatorSet.AffineTransRegion(ho_UpRegionIntersection, out ho_UpRegionIntersectionAffineTrans,
                                hv_HomMat2D, "nearest_neighbor");
                            ho_DownRegionIntersectionAffineTrans.Dispose();
                            HOperatorSet.AffineTransRegion(ho_DownRegionIntersection, out ho_DownRegionIntersectionAffineTrans,
                                hv_HomMat2D, "nearest_neighbor");

                            ho_RegionUnion.Dispose();
                            HOperatorSet.Union2(ho_UpRegionIntersectionAffineTrans, ho_DownRegionIntersectionAffineTrans,
                                out ho_RegionUnion);

                            ho_ImageCorrectionOut.Dispose(); hv_Gamma1.Dispose(); hv_Exception1.Dispose();
                            fit_plane_v10_3d(ho_ImagePart1, ho_RegionUnion, out ho_ImageCorrectionOut,
                                hv_PlaneFilterPercent, 1, out hv_Gamma1, out hv_Exception1);
                            if ((int)(new HTuple(hv_ShakeSuppressOn.TupleEqual(1))) != 0)
                            {

                                if ((int)(new HTuple(hv_ShakeSuppressMethod.TupleEqual("up"))) != 0)
                                {
                                    hv_Mean.Dispose(); hv_Exception1.Dispose();
                                    intensity_ex(ho_UpRegionIntersectionAffineTrans, ho_ImageCorrectionOut,
                                        20, out hv_Mean, out hv_Exception1);
                                }
                                else
                                {
                                    if ((int)(new HTuple(hv_ShakeSuppressMethod.TupleEqual("down"))) != 0)
                                    {
                                        hv_Mean.Dispose(); hv_Exception1.Dispose();
                                        intensity_ex(ho_DownRegionIntersectionAffineTrans, ho_ImageCorrectionOut,
                                            20, out hv_Mean, out hv_Exception1);
                                    }
                                    else
                                    {
                                        hv_Mean.Dispose(); hv_Exception1.Dispose();
                                        intensity_ex(ho_RegionUnion, ho_ImageCorrectionOut, 20, out hv_Mean,
                                            out hv_Exception1);
                                    }
                                }
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    {
                                        HTuple
                                          ExpTmpLocalVar_MeanArray = hv_MeanArray.TupleConcat(
                                            hv_Mean);
                                        hv_MeanArray.Dispose();
                                        hv_MeanArray = ExpTmpLocalVar_MeanArray;
                                    }
                                }
                                if ((int)((new HTuple(hv_ShakeSuppressOn.TupleEqual("true"))).TupleAnd(
                                    new HTuple(hv_i.TupleGreater(0)))) != 0)
                                {
                                    hv_MeanDiff.Dispose();
                                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                    {
                                        hv_MeanDiff = (hv_MeanArray.TupleSelect(
                                            hv_i)) - (hv_MeanArray.TupleSelect(hv_i - 1));
                                    }

                                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                    {
                                        HObject ExpTmpOutVar_0;
                                        HOperatorSet.ScaleImage(ho_ImageCorrectionOut, out ExpTmpOutVar_0,
                                            1, ((hv_MeanArray.TupleSelect(0)) - hv_Mean) - hv_MeanDiff);
                                        ho_ImageCorrectionOut.Dispose();
                                        ho_ImageCorrectionOut = ExpTmpOutVar_0;
                                    }

                                }
                            }
                            if ((int)(new HTuple((new HTuple(hv_Exception1.TupleLength())).TupleGreater(
                                0))) != 0)
                            {
                                hv_Exception.Dispose();
                                hv_Exception = new HTuple(hv_Exception1);
                                ho_DownRegion_COPY_INP_TMP.Dispose();
                                ho_UpRegion_COPY_INP_TMP.Dispose();
                                ho_ImagesArray.Dispose();
                                ho_Rectangle1.Dispose();
                                ho_UpRegionIntersection.Dispose();
                                ho_DownRegionIntersection.Dispose();
                                ho_ImageReduced1.Dispose();
                                ho_ImagePart1.Dispose();
                                ho_UpRegionIntersectionAffineTrans.Dispose();
                                ho_DownRegionIntersectionAffineTrans.Dispose();
                                ho_RegionUnion.Dispose();
                                ho_ImageCorrectionOut.Dispose();
                                ho_ImageSelected.Dispose();
                                ho_ImageLast.Dispose();
                                ho_Imagetile.Dispose();
                                ho_Image.Dispose();

                                hv_Phi.Dispose();
                                hv_Exception1.Dispose();
                                hv_Width.Dispose();
                                hv_Height.Dispose();
                                hv_ForNum.Dispose();
                                hv_Row1.Dispose();
                                hv_Column1.Dispose();
                                hv_Row2.Dispose();
                                hv_Column2.Dispose();
                                hv_MeanArray.Dispose();
                                hv_MeanDiffArray.Dispose();
                                hv_i.Dispose();
                                hv_HomMat2D.Dispose();
                                hv_Area1.Dispose();
                                hv_Row3.Dispose();
                                hv_Column3.Dispose();
                                hv_Row.Dispose();
                                hv_Column.Dispose();
                                hv_Length1.Dispose();
                                hv_Length2.Dispose();
                                hv_Area2.Dispose();
                                hv_Gamma1.Dispose();
                                hv_Mean.Dispose();
                                hv_MeanDiff.Dispose();

                                return;
                            }
                            if ((int)(new HTuple(hv_i.TupleGreater(hv_ForNum - 1))) != 0)
                            {


                                ho_ImageSelected.Dispose();
                                HOperatorSet.SelectObj(ho_ImagesArray, out ho_ImageSelected, 1);
                                ho_ImageLast.Dispose();
                                HOperatorSet.GenImageProto(ho_ImageSelected, out ho_ImageLast, 0);
                                {
                                    HObject ExpTmpOutVar_0;
                                    HOperatorSet.PaintGray(ho_ImageCorrectionOut, ho_ImageLast, out ExpTmpOutVar_0
                                        );
                                    ho_ImageCorrectionOut.Dispose();
                                    ho_ImageCorrectionOut = ExpTmpOutVar_0;
                                }
                                //get_image_size (ImageSelected, Width1, Height1)
                                //get_image_size (ImagePart1, Width0, Height0)
                                //vector_angle_to_rigid (0, 1.0*(Width1-Width0)/2.0, 0, 0, 0, 0, HomMat2D1)
                                //affine_trans_image (ImageCorrectionOut, ImageCorrectionOut, HomMat2D1, 'constant', 'false')
                            }
                            //scale_image (ImageCorrectionOut, ImageScaled, 1, -Mean)
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.ConcatObj(ho_ImagesArray, ho_ImageCorrectionOut, out ExpTmpOutVar_0
                                    );
                                ho_ImagesArray.Dispose();
                                ho_ImagesArray = ExpTmpOutVar_0;
                            }
                            //stop ()

                        }
                        // catch (Exception) 
                        catch (HalconException HDevExpDefaultException2)
                        {
                            HDevExpDefaultException2.ToHTuple(out hv_Exception);
                        }
                    }
                    hv_Exception.Dispose();
                    HOperatorSet.CountObj(ho_ImagesArray, out hv_Exception);
                    ho_Imagetile.Dispose();
                    HOperatorSet.TileImages(ho_ImagesArray, out ho_Imagetile, hv_Exception, "horizontal");
                    ho_Image.Dispose();
                    HOperatorSet.GenImageProto(ho_ImageIn, out ho_Image, 0);
                    ho_ImageOut.Dispose();
                    HOperatorSet.PaintGray(ho_Imagetile, ho_Image, out ho_ImageOut);

                    //stop ()
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    // stop(...); only in hdevelop
                }
                ho_DownRegion_COPY_INP_TMP.Dispose();
                ho_UpRegion_COPY_INP_TMP.Dispose();
                ho_ImagesArray.Dispose();
                ho_Rectangle1.Dispose();
                ho_UpRegionIntersection.Dispose();
                ho_DownRegionIntersection.Dispose();
                ho_ImageReduced1.Dispose();
                ho_ImagePart1.Dispose();
                ho_UpRegionIntersectionAffineTrans.Dispose();
                ho_DownRegionIntersectionAffineTrans.Dispose();
                ho_RegionUnion.Dispose();
                ho_ImageCorrectionOut.Dispose();
                ho_ImageSelected.Dispose();
                ho_ImageLast.Dispose();
                ho_Imagetile.Dispose();
                ho_Image.Dispose();

                hv_Phi.Dispose();
                hv_Exception1.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ForNum.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_MeanArray.Dispose();
                hv_MeanDiffArray.Dispose();
                hv_i.Dispose();
                hv_HomMat2D.Dispose();
                hv_Area1.Dispose();
                hv_Row3.Dispose();
                hv_Column3.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_Area2.Dispose();
                hv_Gamma1.Dispose();
                hv_Mean.Dispose();
                hv_MeanDiff.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_DownRegion_COPY_INP_TMP.Dispose();
                ho_UpRegion_COPY_INP_TMP.Dispose();
                ho_ImagesArray.Dispose();
                ho_Rectangle1.Dispose();
                ho_UpRegionIntersection.Dispose();
                ho_DownRegionIntersection.Dispose();
                ho_ImageReduced1.Dispose();
                ho_ImagePart1.Dispose();
                ho_UpRegionIntersectionAffineTrans.Dispose();
                ho_DownRegionIntersectionAffineTrans.Dispose();
                ho_RegionUnion.Dispose();
                ho_ImageCorrectionOut.Dispose();
                ho_ImageSelected.Dispose();
                ho_ImageLast.Dispose();
                ho_Imagetile.Dispose();
                ho_Image.Dispose();

                hv_Phi.Dispose();
                hv_Exception1.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ForNum.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_MeanArray.Dispose();
                hv_MeanDiffArray.Dispose();
                hv_i.Dispose();
                hv_HomMat2D.Dispose();
                hv_Area1.Dispose();
                hv_Row3.Dispose();
                hv_Column3.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_Area2.Dispose();
                hv_Gamma1.Dispose();
                hv_Mean.Dispose();
                hv_MeanDiff.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void intensity_ex(HObject ho_Region, HObject ho_Image, HTuple hv_FilterPercent,
            out HTuple hv_Mean, out HTuple hv_Exception)
        {




            // Local iconic variables 

            HObject ho_ImageReduced = null, ho_RegionThreshold = null;

            // Local control variables 

            HTuple hv_Min = new HTuple(), hv_Max = new HTuple();
            HTuple hv_Range = new HTuple(), hv_Deviation = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_RegionThreshold);
            hv_Mean = new HTuple();
            hv_Exception = new HTuple();
            try
            {
                // (dev_)set_check ("give_error")
                try
                {
                    //区域内的最小和最大灰度值
                    hv_Min.Dispose(); hv_Max.Dispose(); hv_Range.Dispose();
                    HOperatorSet.MinMaxGray(ho_Region, ho_Image, hv_FilterPercent, out hv_Min,
                        out hv_Max, out hv_Range);

                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_Region, out ho_ImageReduced);
                    ho_RegionThreshold.Dispose();
                    HOperatorSet.Threshold(ho_ImageReduced, out ho_RegionThreshold, hv_Min, hv_Max);
                    hv_Mean.Dispose(); hv_Deviation.Dispose();
                    HOperatorSet.Intensity(ho_RegionThreshold, ho_Image, out hv_Mean, out hv_Deviation);
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);

                }
                ho_ImageReduced.Dispose();
                ho_RegionThreshold.Dispose();

                hv_Min.Dispose();
                hv_Max.Dispose();
                hv_Range.Dispose();
                hv_Deviation.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_RegionThreshold.Dispose();

                hv_Min.Dispose();
                hv_Max.Dispose();
                hv_Range.Dispose();
                hv_Deviation.Dispose();

                throw HDevExpDefaultException;
            }
        }

        // Local procedures 
        public void Go2GenTL_ConfigFileName(HTuple hv_AcqHandle, out HTuple hv_ConfigFile)
        {


            // Initialize local and output iconic variables 
            hv_ConfigFile = new HTuple();
            hv_ConfigFile.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "ConfigFile", out hv_ConfigFile);


            return;
        }

        public void Go2GenTL_CoordinateXYZ(HObject ho_heightMap, HTuple hv_rowIdx, HTuple hv_columnIdx,
            HTuple hv_xOffset, HTuple hv_yOffset, HTuple hv_zOffset, HTuple hv_xResolution,
            HTuple hv_yResolution, HTuple hv_zResolution, out HTuple hv_coordinateXYZ)
        {




            // Local control variables 

            HTuple hv_columnInteger = new HTuple(), hv_rowInteger = new HTuple();
            HTuple hv_heightValue = new HTuple();
            // Initialize local and output iconic variables 
            hv_coordinateXYZ = new HTuple();
            try
            {
                //real-world coordinate = value * resolution + offset. The result is in mm

                if (hv_coordinateXYZ == null)
                    hv_coordinateXYZ = new HTuple();
                hv_coordinateXYZ[0] = (hv_columnIdx * hv_xResolution) + hv_xOffset;
                //Ignore yOffset to get distance relative to the beginning of the part.
                //Include yOffset to get absolute distance
                if (hv_coordinateXYZ == null)
                    hv_coordinateXYZ = new HTuple();
                hv_coordinateXYZ[1] = (hv_rowIdx * hv_yResolution) + hv_yOffset;
                //coordinateXYZ[1] := (rowIdx * yResolution)
                hv_columnInteger.Dispose();
                HOperatorSet.TupleRound(hv_columnIdx, out hv_columnInteger);
                hv_rowInteger.Dispose();
                HOperatorSet.TupleRound(hv_rowIdx, out hv_rowInteger);
                hv_heightValue.Dispose();
                HOperatorSet.GetGrayval(ho_heightMap, hv_rowInteger, hv_columnInteger, out hv_heightValue);
                if (hv_coordinateXYZ == null)
                    hv_coordinateXYZ = new HTuple();
                hv_coordinateXYZ[2] = (hv_heightValue * hv_zResolution) + hv_zOffset;

                hv_columnInteger.Dispose();
                hv_rowInteger.Dispose();
                hv_heightValue.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_columnInteger.Dispose();
                hv_rowInteger.Dispose();
                hv_heightValue.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Go2GenTL_Encoder(HTuple hv_AcqHandle, out HTuple hv_EncoderValue)
        {



            // Local control variables 

            HTuple hv_EncoderValue0 = new HTuple(), hv_EncoderValue1 = new HTuple();
            // Initialize local and output iconic variables 
            hv_EncoderValue = new HTuple();
            try
            {
                hv_EncoderValue0.Dispose();
                HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "EncoderValue0", out hv_EncoderValue0);
                hv_EncoderValue1.Dispose();
                HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "EncoderValue1", out hv_EncoderValue1);
                if (hv_EncoderValue == null)
                    hv_EncoderValue = new HTuple();
                hv_EncoderValue[0] = hv_EncoderValue0;
                if (hv_EncoderValue == null)
                    hv_EncoderValue = new HTuple();
                hv_EncoderValue[1] = hv_EncoderValue1;


                hv_EncoderValue0.Dispose();
                hv_EncoderValue1.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_EncoderValue0.Dispose();
                hv_EncoderValue1.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Go2GenTL_Exposure(HTuple hv_AcqHandle, out HTuple hv_exposure)
        {


            // Initialize local and output iconic variables 
            hv_exposure = new HTuple();
            hv_exposure.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "Exposure", out hv_exposure);


            return;
        }

        public void Go2GenTL_ImageSize(HTuple hv_AcqHandle, out HTuple hv_Width, out HTuple hv_Height)
        {


            // Initialize local and output iconic variables 
            hv_Width = new HTuple();
            hv_Height = new HTuple();
            hv_Width.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "image_width", out hv_Width);
            hv_Height.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "image_height", out hv_Height);


            return;
        }

        public void Go2GenTL_ParseData(HObject ho_Image, out HObject ho_HeightMap, out HObject ho_Intensity,
            out HObject ho_Stamps, HTuple hv_Index, out HTuple hv_NumScans)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            // Local control variables 

            HTuple hv_channelCount = new HTuple(), hv_monoImageWidth = new HTuple();
            HTuple hv_monoImageHeight = new HTuple(), hv_FrameCount = new HTuple();
            HTuple hv_Timestamp = new HTuple(), hv_EncoderPosition = new HTuple();
            HTuple hv_EncoderIndex = new HTuple(), hv_Inputs = new HTuple();
            HTuple hv_xOffset = new HTuple(), hv_xResolution = new HTuple();
            HTuple hv_yOffset = new HTuple(), hv_yResolution = new HTuple();
            HTuple hv_zOffset = new HTuple(), hv_zResolution = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Length = new HTuple();
            HTuple hv_HasIntensity = new HTuple(), hv_SyncTimestamp = new HTuple();
            HTuple hv_MeasurementIds = new HTuple(), hv_MeasurementValues = new HTuple();
            HTuple hv_MeasurementDecisions = new HTuple(), hv_MeasurementDecisionCodes = new HTuple();
            HTuple hv_IntensityPosition = new HTuple(), hv_start = new HTuple();
            HTuple hv_end = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_HeightMap);
            HOperatorSet.GenEmptyObj(out ho_Intensity);
            HOperatorSet.GenEmptyObj(out ho_Stamps);
            hv_NumScans = new HTuple();
            try
            {
                //计算图像的通道数。
                hv_channelCount.Dispose();
                HOperatorSet.CountChannels(ho_Image, out hv_channelCount);

                if ((int)(new HTuple(hv_channelCount.TupleEqual(1))) != 0)
                {

                    hv_monoImageWidth.Dispose(); hv_monoImageHeight.Dispose();
                    HOperatorSet.GetImageSize(ho_Image, out hv_monoImageWidth, out hv_monoImageHeight);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Stamps.Dispose();
                        HOperatorSet.CropRectangle1(ho_Image, out ho_Stamps, hv_monoImageHeight - 1,
                            0, hv_monoImageHeight - 1, hv_monoImageWidth);
                    }

                    hv_FrameCount.Dispose(); hv_Timestamp.Dispose(); hv_EncoderPosition.Dispose(); hv_EncoderIndex.Dispose(); hv_Inputs.Dispose(); hv_xOffset.Dispose(); hv_xResolution.Dispose(); hv_yOffset.Dispose(); hv_yResolution.Dispose(); hv_zOffset.Dispose(); hv_zResolution.Dispose(); hv_Width.Dispose(); hv_Length.Dispose(); hv_HasIntensity.Dispose(); hv_NumScans.Dispose(); hv_SyncTimestamp.Dispose(); hv_MeasurementIds.Dispose(); hv_MeasurementValues.Dispose(); hv_MeasurementDecisions.Dispose(); hv_MeasurementDecisionCodes.Dispose();
                    Go2GenTL_ParseStamps(ho_Stamps, out hv_FrameCount, out hv_Timestamp, out hv_EncoderPosition,
                        out hv_EncoderIndex, out hv_Inputs, out hv_xOffset, out hv_xResolution,
                        out hv_yOffset, out hv_yResolution, out hv_zOffset, out hv_zResolution,
                        out hv_Width, out hv_Length, out hv_HasIntensity, out hv_NumScans, out hv_SyncTimestamp,
                        out hv_MeasurementIds, out hv_MeasurementValues, out hv_MeasurementDecisions,
                        out hv_MeasurementDecisionCodes);

                    //* Mono output does not support multiple heightmaps, assuming index is 0
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_HeightMap.Dispose();
                        HOperatorSet.CropRectangle1(ho_Image, out ho_HeightMap, 0, 0, hv_Length - 1,
                            hv_Width - 1);
                    }
                    if ((int)(new HTuple(hv_HasIntensity.TupleEqual(1))) != 0)
                    {
                        hv_IntensityPosition.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_IntensityPosition = (hv_monoImageHeight - 1) / 2;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Intensity.Dispose();
                            HOperatorSet.CropRectangle1(ho_Image, out ho_Intensity, hv_IntensityPosition,
                                0, (hv_IntensityPosition + hv_Length) - 1, hv_Width - 1);
                        }
                    }
                    else
                    {
                        ho_Intensity.Dispose();
                        HOperatorSet.GenImageConst(out ho_Intensity, "byte", hv_Width, hv_Length);
                    }

                }
                else if ((int)(new HTuple(hv_channelCount.TupleEqual(3))) != 0)
                {
                    //将三通道图像转换为三个图像。
                    ho_HeightMap.Dispose(); ho_Intensity.Dispose(); ho_Stamps.Dispose();
                    HOperatorSet.Decompose3(ho_Image, out ho_HeightMap, out ho_Intensity, out ho_Stamps
                        );

                    hv_FrameCount.Dispose(); hv_Timestamp.Dispose(); hv_EncoderPosition.Dispose(); hv_EncoderIndex.Dispose(); hv_Inputs.Dispose(); hv_xOffset.Dispose(); hv_xResolution.Dispose(); hv_yOffset.Dispose(); hv_yResolution.Dispose(); hv_zOffset.Dispose(); hv_zResolution.Dispose(); hv_Width.Dispose(); hv_Length.Dispose(); hv_HasIntensity.Dispose(); hv_NumScans.Dispose(); hv_SyncTimestamp.Dispose(); hv_MeasurementIds.Dispose(); hv_MeasurementValues.Dispose(); hv_MeasurementDecisions.Dispose(); hv_MeasurementDecisionCodes.Dispose();
                    Go2GenTL_ParseStamps(ho_Stamps, out hv_FrameCount, out hv_Timestamp, out hv_EncoderPosition,
                        out hv_EncoderIndex, out hv_Inputs, out hv_xOffset, out hv_xResolution,
                        out hv_yOffset, out hv_yResolution, out hv_zOffset, out hv_zResolution,
                        out hv_Width, out hv_Length, out hv_HasIntensity, out hv_NumScans, out hv_SyncTimestamp,
                        out hv_MeasurementIds, out hv_MeasurementValues, out hv_MeasurementDecisions,
                        out hv_MeasurementDecisionCodes);

                    //* Split Height Map
                    hv_start.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_start = (hv_Index + 0) * hv_Length;
                    }
                    hv_end.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_end = ((hv_Index + 1) * hv_Length) - 1;
                    }

                    if ((int)(new HTuple(hv_NumScans.TupleGreater(hv_Index))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.CropRectangle1(ho_HeightMap, out ExpTmpOutVar_0, hv_start,
                                0, hv_end, hv_Width - 1);
                            ho_HeightMap.Dispose();
                            ho_HeightMap = ExpTmpOutVar_0;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.CropRectangle1(ho_Intensity, out ExpTmpOutVar_0, hv_start,
                                0, hv_end, hv_Width - 1);
                            ho_Intensity.Dispose();
                            ho_Intensity = ExpTmpOutVar_0;
                        }
                    }

                }


                hv_channelCount.Dispose();
                hv_monoImageWidth.Dispose();
                hv_monoImageHeight.Dispose();
                hv_FrameCount.Dispose();
                hv_Timestamp.Dispose();
                hv_EncoderPosition.Dispose();
                hv_EncoderIndex.Dispose();
                hv_Inputs.Dispose();
                hv_xOffset.Dispose();
                hv_xResolution.Dispose();
                hv_yOffset.Dispose();
                hv_yResolution.Dispose();
                hv_zOffset.Dispose();
                hv_zResolution.Dispose();
                hv_Width.Dispose();
                hv_Length.Dispose();
                hv_HasIntensity.Dispose();
                hv_SyncTimestamp.Dispose();
                hv_MeasurementIds.Dispose();
                hv_MeasurementValues.Dispose();
                hv_MeasurementDecisions.Dispose();
                hv_MeasurementDecisionCodes.Dispose();
                hv_IntensityPosition.Dispose();
                hv_start.Dispose();
                hv_end.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_channelCount.Dispose();
                hv_monoImageWidth.Dispose();
                hv_monoImageHeight.Dispose();
                hv_FrameCount.Dispose();
                hv_Timestamp.Dispose();
                hv_EncoderPosition.Dispose();
                hv_EncoderIndex.Dispose();
                hv_Inputs.Dispose();
                hv_xOffset.Dispose();
                hv_xResolution.Dispose();
                hv_yOffset.Dispose();
                hv_yResolution.Dispose();
                hv_zOffset.Dispose();
                hv_zResolution.Dispose();
                hv_Width.Dispose();
                hv_Length.Dispose();
                hv_HasIntensity.Dispose();
                hv_SyncTimestamp.Dispose();
                hv_MeasurementIds.Dispose();
                hv_MeasurementValues.Dispose();
                hv_MeasurementDecisions.Dispose();
                hv_MeasurementDecisionCodes.Dispose();
                hv_IntensityPosition.Dispose();
                hv_start.Dispose();
                hv_end.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Go2GenTL_ParseStamps(HObject ho_Stamps, out HTuple hv_FrameCount,
            out HTuple hv_Timestamp, out HTuple hv_EncoderPosition, out HTuple hv_EncoderIndex,
            out HTuple hv_Inputs, out HTuple hv_xOffset, out HTuple hv_xResolution, out HTuple hv_yOffset,
            out HTuple hv_yResolution, out HTuple hv_zOffset, out HTuple hv_zResolution,
            out HTuple hv_Width, out HTuple hv_Length, out HTuple hv_HasIntensity, out HTuple hv_NumScans,
            out HTuple hv_SyncTimestamp, out HTuple hv_MeasurementIds, out HTuple hv_MeasurementValues,
            out HTuple hv_MeasurementDecisions, out HTuple hv_MeasurementDecisionCodes)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_NumMeasurements = new HTuple(), hv_measurementsOffset = new HTuple();
            HTuple hv_i = new HTuple(), hv_id = new HTuple(), hv_val = new HTuple();
            HTuple hv_valf = new HTuple(), hv_decision = new HTuple();
            HTuple hv_code = new HTuple();
            // Initialize local and output iconic variables 
            hv_FrameCount = new HTuple();
            hv_Timestamp = new HTuple();
            hv_EncoderPosition = new HTuple();
            hv_EncoderIndex = new HTuple();
            hv_Inputs = new HTuple();
            hv_xOffset = new HTuple();
            hv_xResolution = new HTuple();
            hv_yOffset = new HTuple();
            hv_yResolution = new HTuple();
            hv_zOffset = new HTuple();
            hv_zResolution = new HTuple();
            hv_Width = new HTuple();
            hv_Length = new HTuple();
            hv_HasIntensity = new HTuple();
            hv_NumScans = new HTuple();
            hv_SyncTimestamp = new HTuple();
            hv_MeasurementIds = new HTuple();
            hv_MeasurementValues = new HTuple();
            hv_MeasurementDecisions = new HTuple();
            hv_MeasurementDecisionCodes = new HTuple();
            try
            {
                //* Extract the stamp information from the buffer
                hv_FrameCount.Dispose();
                Go2GenTLStamp(ho_Stamps, 1, out hv_FrameCount);
                hv_Timestamp.Dispose();
                Go2GenTLStamp(ho_Stamps, 2, out hv_Timestamp);
                hv_EncoderPosition.Dispose();
                Go2GenTLStamp(ho_Stamps, 3, out hv_EncoderPosition);
                hv_EncoderIndex.Dispose();
                Go2GenTLStamp(ho_Stamps, 4, out hv_EncoderIndex);
                hv_Inputs.Dispose();
                Go2GenTLStamp(ho_Stamps, 5, out hv_Inputs);
                hv_xOffset.Dispose();
                Go2GenTLStamp(ho_Stamps, 6, out hv_xOffset);
                hv_xResolution.Dispose();
                Go2GenTLStamp(ho_Stamps, 7, out hv_xResolution);
                hv_yOffset.Dispose();
                Go2GenTLStamp(ho_Stamps, 8, out hv_yOffset);
                hv_yResolution.Dispose();
                Go2GenTLStamp(ho_Stamps, 9, out hv_yResolution);
                hv_zOffset.Dispose();
                Go2GenTLStamp(ho_Stamps, 10, out hv_zOffset);
                hv_zResolution.Dispose();
                Go2GenTLStamp(ho_Stamps, 11, out hv_zResolution);
                hv_Width.Dispose();
                Go2GenTLStamp(ho_Stamps, 12, out hv_Width);
                hv_Length.Dispose();
                Go2GenTLStamp(ho_Stamps, 13, out hv_Length);
                hv_HasIntensity.Dispose();
                Go2GenTLStamp(ho_Stamps, 14, out hv_HasIntensity);
                hv_NumScans.Dispose();
                Go2GenTLStamp(ho_Stamps, 15, out hv_NumScans);
                hv_SyncTimestamp.Dispose();
                Go2GenTLStamp(ho_Stamps, 16, out hv_SyncTimestamp);
                hv_NumMeasurements.Dispose();
                Go2GenTLStamp(ho_Stamps, 17, out hv_NumMeasurements);
                hv_measurementsOffset.Dispose();
                hv_measurementsOffset = 18;

                //* Change Offset and resolution back to floating point and described in mm
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_xOffset = hv_xOffset / 1000000.0;
                        hv_xOffset.Dispose();
                        hv_xOffset = ExpTmpLocalVar_xOffset;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_yOffset = hv_yOffset / 1000000.0;
                        hv_yOffset.Dispose();
                        hv_yOffset = ExpTmpLocalVar_yOffset;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_zOffset = hv_zOffset / 1000000.0;
                        hv_zOffset.Dispose();
                        hv_zOffset = ExpTmpLocalVar_zOffset;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_xResolution = hv_xResolution / 1000000.0;
                        hv_xResolution.Dispose();
                        hv_xResolution = ExpTmpLocalVar_xResolution;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_yResolution = hv_yResolution / 1000000.0;
                        hv_yResolution.Dispose();
                        hv_yResolution = ExpTmpLocalVar_yResolution;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_zResolution = hv_zResolution / 1000000.0;
                        hv_zResolution.Dispose();
                        hv_zResolution = ExpTmpLocalVar_zResolution;
                    }
                }

                //* Extract the measurements
                if ((int)(new HTuple(hv_NumMeasurements.TupleGreater(0))) != 0)
                {
                    hv_MeasurementIds.Dispose();
                    hv_MeasurementIds = 0;
                    hv_MeasurementValues.Dispose();
                    hv_MeasurementValues = 0;
                    hv_MeasurementDecisions.Dispose();
                    hv_MeasurementDecisions = 0;
                    hv_MeasurementDecisionCodes.Dispose();
                    hv_MeasurementDecisionCodes = 0;
                    HTuple end_val34 = hv_NumMeasurements - 1;
                    HTuple step_val34 = 1;
                    for (hv_i = 0; hv_i.Continue(end_val34, step_val34); hv_i = hv_i.TupleAdd(step_val34))
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_id.Dispose();
                            Go2GenTLStamp(ho_Stamps, (hv_measurementsOffset + (hv_i * 3)) + 0, out hv_id);
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_val.Dispose();
                            Go2GenTLStamp(ho_Stamps, (hv_measurementsOffset + (hv_i * 3)) + 1, out hv_val);
                        }
                        hv_valf.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_valf = hv_val / 1000000.0;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_decision.Dispose();
                            Go2GenTLStamp(ho_Stamps, (hv_measurementsOffset + (hv_i * 3)) + 2, out hv_decision);
                        }
                        hv_code.Dispose();
                        HOperatorSet.TupleRsh(hv_decision, 16, out hv_code);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_decision = hv_decision.TupleBand(
                                    255);
                                hv_decision.Dispose();
                                hv_decision = ExpTmpLocalVar_decision;
                            }
                        }

                        if (hv_MeasurementIds == null)
                            hv_MeasurementIds = new HTuple();
                        hv_MeasurementIds[hv_i] = hv_id;
                        if (hv_MeasurementValues == null)
                            hv_MeasurementValues = new HTuple();
                        hv_MeasurementValues[hv_i] = hv_valf;
                        if (hv_MeasurementDecisions == null)
                            hv_MeasurementDecisions = new HTuple();
                        hv_MeasurementDecisions[hv_i] = hv_decision;
                        if (hv_MeasurementDecisionCodes == null)
                            hv_MeasurementDecisionCodes = new HTuple();
                        hv_MeasurementDecisionCodes[hv_i] = hv_code;
                    }
                }


                hv_NumMeasurements.Dispose();
                hv_measurementsOffset.Dispose();
                hv_i.Dispose();
                hv_id.Dispose();
                hv_val.Dispose();
                hv_valf.Dispose();
                hv_decision.Dispose();
                hv_code.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_NumMeasurements.Dispose();
                hv_measurementsOffset.Dispose();
                hv_i.Dispose();
                hv_id.Dispose();
                hv_val.Dispose();
                hv_valf.Dispose();
                hv_decision.Dispose();
                hv_code.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Go2GenTL_ResampleMode(HTuple hv_AcqHandle, out HTuple hv_ResampleMode)
        {


            // Initialize local and output iconic variables 
            hv_ResampleMode = new HTuple();
            hv_ResampleMode.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "ResampleMode", out hv_ResampleMode);


            return;
        }

        public void Go2GenTL_SetConfigFileName(HTuple hv_AcqHandle, HTuple hv_ConfigFileName)
        {


            // Initialize local and output iconic variables 
            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "ConfigFile", hv_ConfigFileName);


            return;
        }

        public void Go2GenTL_SetExposure(HTuple hv_AcqHandle, HTuple hv_exposure)
        {


            // Initialize local and output iconic variables 
            HOperatorSet.SetFramegrabberParam(hv_AcqHandle, "Exposure", hv_exposure);


            return;
        }

        public void Go2GenTL_Transformation(HTuple hv_AcqHandle, out HTuple hv_XOffset,
            out HTuple hv_ZOffset, out HTuple hv_Angle, out HTuple hv_Orientation, out HTuple hv_ClearanceDistance)
        {


            // Initialize local and output iconic variables 
            hv_XOffset = new HTuple();
            hv_ZOffset = new HTuple();
            hv_Angle = new HTuple();
            hv_Orientation = new HTuple();
            hv_ClearanceDistance = new HTuple();
            hv_XOffset.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "TransformationXOffsetReg", out hv_XOffset);
            hv_ZOffset.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "TransformationZOffsetReg", out hv_ZOffset);
            hv_Angle.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "TransformationAngleReg", out hv_Angle);
            hv_Orientation.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "TransformationOrientationReg",
                out hv_Orientation);
            hv_ClearanceDistance.Dispose();
            HOperatorSet.GetFramegrabberParam(hv_AcqHandle, "ClearanceDistanceReg", out hv_ClearanceDistance);


            return;
        }

        public void Go2GenTLStamp(HObject ho_Stamps, HTuple hv_Index, out HTuple hv_Value)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_test_value = new HTuple(), hv_is64bit = new HTuple();
            HTuple hv_tempvalue0 = new HTuple(), hv_tempvalue1 = new HTuple();
            HTuple hv_tempvalue2 = new HTuple(), hv_tempvalue3 = new HTuple();
            // Initialize local and output iconic variables 
            hv_Value = new HTuple();
            try
            {
                //Check if we are on a 64-bit machine
                hv_test_value.Dispose();
                hv_test_value = 0xFFFFFFFF;
                if ((int)(new HTuple(hv_test_value.TupleGreater(0))) != 0)
                {
                    hv_is64bit.Dispose();
                    hv_is64bit = 1;
                }
                else
                {
                    hv_is64bit.Dispose();
                    hv_is64bit = 0;
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_tempvalue0.Dispose();
                    HOperatorSet.GetGrayval(ho_Stamps, 0, hv_Index * 4, out hv_tempvalue0);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_tempvalue1.Dispose();
                    HOperatorSet.GetGrayval(ho_Stamps, 0, (hv_Index * 4) + 1, out hv_tempvalue1);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_tempvalue2.Dispose();
                    HOperatorSet.GetGrayval(ho_Stamps, 0, (hv_Index * 4) + 2, out hv_tempvalue2);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_tempvalue3.Dispose();
                    HOperatorSet.GetGrayval(ho_Stamps, 0, (hv_Index * 4) + 3, out hv_tempvalue3);
                }

                //The actual stamp from the sensor is 64-bit. tempvalue0 is the most significant 16-bit (i.e. the top bit is the sign bit)
                //The code below assumes we only need the bottom 32-bit information. User need to update this conversion function if they want to
                //return 64-bit value.

                if ((int)(new HTuple(hv_is64bit.TupleEqual(1))) != 0)
                {
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleLsh(hv_tempvalue0, 48, out ExpTmpOutVar_0);
                        hv_tempvalue0.Dispose();
                        hv_tempvalue0 = ExpTmpOutVar_0;
                    }
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleLsh(hv_tempvalue1, 32, out ExpTmpOutVar_0);
                        hv_tempvalue1.Dispose();
                        hv_tempvalue1 = ExpTmpOutVar_0;
                    }
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleLsh(hv_tempvalue2, 16, out ExpTmpOutVar_0);
                        hv_tempvalue2.Dispose();
                        hv_tempvalue2 = ExpTmpOutVar_0;
                    }
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleLsh(hv_tempvalue3, 0, out ExpTmpOutVar_0);
                        hv_tempvalue3.Dispose();
                        hv_tempvalue3 = ExpTmpOutVar_0;
                    }
                    hv_Value.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Value = ((hv_tempvalue0 + hv_tempvalue1) + hv_tempvalue2) + hv_tempvalue3;
                    }
                }
                else
                {
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleLsh(hv_tempvalue2, 16, out ExpTmpOutVar_0);
                        hv_tempvalue2.Dispose();
                        hv_tempvalue2 = ExpTmpOutVar_0;
                    }
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleLsh(hv_tempvalue3, 0, out ExpTmpOutVar_0);
                        hv_tempvalue3.Dispose();
                        hv_tempvalue3 = ExpTmpOutVar_0;
                    }
                    hv_Value.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Value = hv_tempvalue2 + hv_tempvalue3;
                    }
                }

                hv_test_value.Dispose();
                hv_is64bit.Dispose();
                hv_tempvalue0.Dispose();
                hv_tempvalue1.Dispose();
                hv_tempvalue2.Dispose();
                hv_tempvalue3.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_test_value.Dispose();
                hv_is64bit.Dispose();
                hv_tempvalue0.Dispose();
                hv_tempvalue1.Dispose();
                hv_tempvalue2.Dispose();
                hv_tempvalue3.Dispose();

                throw HDevExpDefaultException;
            }
        }

        #endregion
        // Main procedure 

    }
}
