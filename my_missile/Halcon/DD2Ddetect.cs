using HalconDotNet;
using HKING.Logs.Manager;
using Missile.Halcon;
using System.IO;

namespace HalconDotNetDD2Ddetect
{
    public class DD2D
    {
        // Procedures 
        // Local procedures 
        public void DD2Ddetect(HTuple hv_WindowHandle, HTuple hv_imgParams, HTuple hv_sourcedir,
          HTuple hv_savedir,string AllImg, HTuple hv_txtfile)
        {



            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_imgs, ho_imgParts, ho_imgsOut, ho_ImageOUT;
            HObject ho_Image = null, ho_ROI_0 = null, ho_ImageRed_0 = null;
            HObject ho_Regions2 = null, ho_ConnectedRegions = null, ho_SelectedRegions = null;
            HObject ho_RegionUnion = null, ho_RegionClosing = null, ho_Rectangle = null;
            HObject ho_ROI_1 = null, ho_ImageRed_1 = null, ho_Region = null;
            HObject ho_ConnectedRegions1 = null, ho_SelectedRegions1 = null;
            HObject ho_RegionUnion1 = null, ho_Rectangle1 = null, ho_Image_joint = null;
            HObject ho_ROI_3 = null, ho_ImageReduced = null, ho_ImageMedian = null;
            HObject ho_ImageSub = null, ho_Regions1 = null, ho_RegionFillUp = null;
            HObject ho_ImagePart = null, ho_Rectangle2, ho_ImageReduced2;
            HObject ho_ImageOUT_Reduced, ho_ConnectedRegions2, ho_ObjectSelected = null;

            // Local control variables 

            HTuple hv_Width_IN = new HTuple(), hv_Height_IN = new HTuple();
            HTuple hv_DD_2D_front = new HTuple(), hv_DD_2D_behind = new HTuple();
            HTuple hv_Height = new HTuple(), hv_Width = new HTuple();
            HTuple hv_I_W = new HTuple(), hv_I_H = new HTuple(), hv_I_Length = new HTuple();
            HTuple hv_DD_Length_out = new HTuple(), hv_Files = new HTuple();
            HTuple hv_Index = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_Row11 = new HTuple();
            HTuple hv_Column11 = new HTuple(), hv_Row21 = new HTuple();
            HTuple hv_Column21 = new HTuple(), hv_A = new HTuple();
            HTuple hv_B = new HTuple(), hv_DD_Length = new HTuple();
            HTuple hv_DD_2D_front_pix = new HTuple(), hv_DD_2D_behind_pix = new HTuple();
            HTuple hv_Index1 = new HTuple(), hv_flaw_length_f = new HTuple();
            HTuple hv_flaw_length_b = new HTuple(), hv_Rows_1 = new HTuple();
            HTuple hv_Columns_1 = new HTuple(), hv_Rows = new HTuple();
            HTuple hv_Columns = new HTuple(), hv_Grayvals = new HTuple();
            HTuple hv_Rows_2 = new HTuple(), hv_Columns_2 = new HTuple();
            HTuple hv_MSecond = new HTuple(), hv_Second = new HTuple();
            HTuple hv_Minute = new HTuple(), hv_Hour = new HTuple();
            HTuple hv_Day = new HTuple(), hv_YDay = new HTuple(), hv_Month = new HTuple();
            HTuple hv_Year = new HTuple(), hv_AA = new HTuple(), hv_Number = new HTuple();
            HTuple hv_FileHandle = new HTuple(), hv_Index2 = new HTuple();
            HTuple hv_Row_NG = new HTuple(), hv_Column_NG = new HTuple();
            HTuple hv_Radius_NG = new HTuple(), hv_x = new HTuple();
            HTuple hv_y = new HTuple(), hv_r = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_imgs);
            HOperatorSet.GenEmptyObj(out ho_imgParts);
            HOperatorSet.GenEmptyObj(out ho_imgsOut);
            HOperatorSet.GenEmptyObj(out ho_ImageOUT);
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_ROI_0);
            HOperatorSet.GenEmptyObj(out ho_ImageRed_0);
            HOperatorSet.GenEmptyObj(out ho_Regions2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ROI_1);
            HOperatorSet.GenEmptyObj(out ho_ImageRed_1);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_Image_joint);
            HOperatorSet.GenEmptyObj(out ho_ROI_3);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImageMedian);
            HOperatorSet.GenEmptyObj(out ho_ImageSub);
            HOperatorSet.GenEmptyObj(out ho_Regions1);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_Rectangle2);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
            HOperatorSet.GenEmptyObj(out ho_ImageOUT_Reduced);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
            try
            {
                ho_imgs.Dispose();
                HOperatorSet.GenEmptyObj(out ho_imgs);
                ho_imgParts.Dispose();
                HOperatorSet.GenEmptyObj(out ho_imgParts);
                ho_imgsOut.Dispose();
                HOperatorSet.GenEmptyObj(out ho_imgsOut);
                //************************Main
                //*Param Initialized
                //**拼接图片单张剪切区域赋值
                hv_Width_IN.Dispose();
                {
                    hv_Width_IN = hv_imgParams.TupleSelect(
                        0);
                }
                hv_Height_IN.Dispose();
                {
                    hv_Height_IN = hv_imgParams.TupleSelect(
                        1);
                }
                //***贴胶区域赋值
                hv_DD_2D_front.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_DD_2D_front = hv_imgParams.TupleSelect(
                        2);
                }
                hv_DD_2D_behind.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_DD_2D_behind = hv_imgParams.TupleSelect(
                        3);
                }
                hv_Height.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Height = hv_imgParams.TupleSelect(
                        4);
                }
                hv_Width.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Width = hv_imgParams.TupleSelect(
                        5);
                }
                //***数值初始化
                hv_I_W.Dispose();
                hv_I_W = 15;
                hv_I_H.Dispose();
                hv_I_H = 0;
                hv_I_Length.Dispose();
                hv_I_Length = 0;
                hv_DD_Length_out.Dispose();
                hv_DD_Length_out = 1.0;

                ho_ImageOUT.Dispose();
                HOperatorSet.GenImageConst(out ho_ImageOUT, "byte", hv_Width, hv_Height);
                //************
                hv_Files.Dispose();
                HOperatorSet.ListFiles(hv_sourcedir, "files", out hv_Files);
                //for Index0 := 0 to |Files|-1 by 1
                //*     read_image (Image, Files[Index0])
                if (HDevWindowStack.IsOpen())
                {
                    //dev_display (Image)
                }
                //endfor
                //stop ()
                //***采集图片
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_Files.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    //try
                    //grab_image_async (Image, AcqHandle, -1)
                    //catch (Exception)
                    //Index := Index-1
                    //continue
                    //endtry
                    ho_Image.Dispose();
                    HOperatorSet.ReadImage(out ho_Image, hv_Files.TupleSelect(hv_Index));
                    //*****存图
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_imgsOut, ho_Image, out ExpTmpOutVar_0);
                        ho_imgsOut.Dispose();
                        ho_imgsOut = ExpTmpOutVar_0;
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_I_H = 1 + hv_I_H;
                            hv_I_H.Dispose();
                            hv_I_H = ExpTmpLocalVar_I_H;
                        }
                    }
                    //**一行扫描结束
                    if ((int)(new HTuple(hv_I_H.TupleGreater(33))) != 0)
                    {
                        //********第一张筒体开始计算
                        ho_Image.Dispose();
                        HOperatorSet.SelectObj(ho_imgsOut, out ho_Image, 1);
                        ho_ROI_0.Dispose();
                        HOperatorSet.GenRectangle1(out ho_ROI_0, 10, 746, 1942, 1850);
                        ho_ImageRed_0.Dispose();
                        HOperatorSet.ReduceDomain(ho_Image, ho_ROI_0, out ho_ImageRed_0);

                        ho_Regions2.Dispose();
                        HOperatorSet.Threshold(ho_ImageRed_0, out ho_Regions2, 13, 241);
                        ho_ConnectedRegions.Dispose();
                        HOperatorSet.Connection(ho_Regions2, out ho_ConnectedRegions);
                        ho_SelectedRegions.Dispose();
                        HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area",
                            "and", 90000, 99999999);
                        ho_RegionUnion.Dispose();
                        HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                        ho_RegionClosing.Dispose();
                        HOperatorSet.ClosingRectangle1(ho_RegionUnion, out ho_RegionClosing, 10,
                            10);
                        hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_RegionUnion, out hv_Row1, out hv_Column1,
                            out hv_Row2, out hv_Column2);
                        ho_Rectangle.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row1, hv_Column1, hv_Row2,
                            hv_Column2);

                        //********最后1张筒体结束计算

                        ho_Image.Dispose();
                        HOperatorSet.SelectObj(ho_imgsOut, out ho_Image, 33);
                        ho_ROI_1.Dispose();
                        HOperatorSet.GenRectangle1(out ho_ROI_1, 10, 746, 1942, 1850);
                        ho_ImageRed_1.Dispose();
                        HOperatorSet.ReduceDomain(ho_Image, ho_ROI_1, out ho_ImageRed_1);
                        ho_Region.Dispose();
                        HOperatorSet.Threshold(ho_ImageRed_1, out ho_Region, 13, 241);
                        ho_ConnectedRegions1.Dispose();
                        HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions1);
                        ho_SelectedRegions1.Dispose();
                        HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1,
                            "area", "and", 90000, 99999999);
                        ho_RegionUnion1.Dispose();
                        HOperatorSet.Union1(ho_SelectedRegions1, out ho_RegionUnion1);
                        hv_Row11.Dispose(); hv_Column11.Dispose(); hv_Row21.Dispose(); hv_Column21.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_RegionUnion1, out hv_Row11, out hv_Column11,
                            out hv_Row21, out hv_Column21);
                        ho_Rectangle1.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle1, hv_Row11, hv_Column11, hv_Row21,
                            hv_Column21);
                        //********筒体长度计算
                        hv_A.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_A = (1944.0 - hv_Row1) / 27.3;
                        }
                        hv_B.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_B = hv_Row21 / 27.3;
                        }
                        if (hv_DD_Length == null)
                            hv_DD_Length = new HTuple();
                        hv_DD_Length[hv_I_Length] = (hv_A + hv_B) + 1530.0;
                        hv_DD_Length_out.Dispose();
                        HOperatorSet.TupleMean(hv_DD_Length, out hv_DD_Length_out);
                        //***********拼接及计算缺陷
                        //*********** 计算缺陷处理区域
                        hv_DD_2D_front_pix.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_DD_2D_front_pix = (hv_DD_2D_front * 27.5) + hv_Row1;
                        }
                        hv_DD_2D_behind_pix.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_DD_2D_behind_pix = (hv_DD_2D_behind * 27.5) + hv_Row1;
                        }

                        for (hv_Index1 = 1; (int)hv_Index1 <= 33; hv_Index1 = (int)hv_Index1 + 1)
                        {
                            //stop ()
                            ho_Image_joint.Dispose();
                            HOperatorSet.SelectObj(ho_imgsOut, out ho_Image_joint, hv_Index1);




                            //*********** 计算缺陷

                            hv_flaw_length_f.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_flaw_length_f = hv_Height_IN * hv_Index1;
                            }
                            hv_flaw_length_b.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_flaw_length_b = hv_Height_IN * (hv_Index1 - 1);
                            }
                            if ((int)((new HTuple(hv_flaw_length_f.TupleGreater(hv_DD_2D_front_pix))).TupleAnd(
                                new HTuple(hv_flaw_length_b.TupleLess(hv_DD_2D_behind_pix)))) != 0)
                            {
                                hv_Rows_1.Dispose();
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_Rows_1 = 1944 - (hv_flaw_length_f - hv_DD_2D_front_pix);
                                }
                                hv_Columns_1.Dispose();
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_Columns_1 = (hv_DD_2D_behind_pix - (hv_Height_IN * hv_Index1)) + 1929;
                                }
                                ho_ROI_3.Dispose();
                                HOperatorSet.GenRectangle1(out ho_ROI_3, hv_Rows_1, 746, hv_Columns_1,
                                    1769);
                                ho_ImageReduced.Dispose();
                                HOperatorSet.ReduceDomain(ho_Image_joint, ho_ROI_3, out ho_ImageReduced
                                    );

                                ho_ImageMedian.Dispose();
                                HOperatorSet.MedianImage(ho_ImageReduced, out ho_ImageMedian, "square",
                                    150, "mirrored");
                                ho_ImageSub.Dispose();
                                HOperatorSet.SubImage(ho_ImageReduced, ho_ImageMedian, out ho_ImageSub,
                                    3, 255);
                                ho_Regions1.Dispose();
                                HOperatorSet.Threshold(ho_ImageSub, out ho_Regions1, 0, 30);
                                ho_RegionFillUp.Dispose();
                                HOperatorSet.FillUp(ho_Regions1, out ho_RegionFillUp);
                                ho_ConnectedRegions.Dispose();
                                HOperatorSet.Connection(ho_RegionFillUp, out ho_ConnectedRegions);
                                ho_RegionClosing.Dispose();
                                HOperatorSet.DilationCircle(ho_ConnectedRegions, out ho_RegionClosing,
                                    5);
                                HOperatorSet.OverpaintRegion(ho_Image_joint, ho_RegionClosing, 0, "fill");

                                //stop ()
                            }

                            //***********拼接
                            ho_ImagePart.Dispose();
                            HOperatorSet.CropRectangle1(ho_Image_joint, out ho_ImagePart, 475, 746,
                                1942, 1700);
                            hv_Rows.Dispose(); hv_Columns.Dispose();
                            HOperatorSet.GetRegionPoints(ho_ImagePart, out hv_Rows, out hv_Columns);
                            hv_Grayvals.Dispose();
                            HOperatorSet.GetGrayval(ho_ImagePart, hv_Rows, hv_Columns, out hv_Grayvals);
                            hv_Rows_2.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Rows_2 = hv_Rows + (hv_Height_IN * (hv_Index1 - 1));
                            }
                            hv_Columns_2.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Columns_2 = hv_Columns + (hv_Width_IN * hv_I_W);
                            }
                            HOperatorSet.SetGrayval(ho_ImageOUT, hv_Rows_2, hv_Columns_2, hv_Grayvals);
                            //************
                            //stop ()
                            HalconHelp.ImageFitWindow(ho_ImageOUT, hv_WindowHandle, true);
                        }


                        //*********初始化单行图片数组
                        ho_imgsOut.Dispose();
                        HOperatorSet.GenEmptyObj(out ho_imgsOut);

                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_I_Length = 1 + hv_I_Length;
                                hv_I_Length.Dispose();
                                hv_I_Length = ExpTmpLocalVar_I_Length;
                            }
                        }
                        hv_I_H.Dispose();
                        hv_I_H = 0;
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_I_W = hv_I_W - 1;
                                hv_I_W.Dispose();
                                hv_I_W = ExpTmpLocalVar_I_W;
                            }
                        }
                    }


                }

                //*********保存图片
                //stop ()

                hv_MSecond.Dispose(); hv_Second.Dispose(); hv_Minute.Dispose(); hv_Hour.Dispose(); hv_Day.Dispose(); hv_YDay.Dispose(); hv_Month.Dispose(); hv_Year.Dispose();
                HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute, out hv_Hour,
                    out hv_Day, out hv_YDay, out hv_Month, out hv_Year);
                HalconHelp.ImageFitWindow(ho_ImageOUT, hv_WindowHandle, true);
                HOperatorSet.WriteImage(ho_ImageOUT, "bmp", 0, AllImg);


                //*************************拼接完成全图缺陷定位
                ho_Rectangle2.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle2, hv_DD_2D_front_pix, 0, hv_DD_2D_behind_pix,
                    hv_Width_IN * 16);
                ho_ImageReduced2.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageOUT, ho_Rectangle2, out ho_ImageReduced2);
                ho_ImageOUT_Reduced.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced2, out ho_ImageOUT_Reduced, 0, 10);
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_ImageOUT_Reduced, out ho_ConnectedRegions2);

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_ConnectedRegions2, out hv_Number);
                //*******************读取TXT文件
                if (HDevWindowStack.IsOpen())
                {
                    //dev_set_line_width (5)
                }
                if (HDevWindowStack.IsOpen())
                {
                    //dev_get_window (WindowHandleOut)
                }
                if (HDevWindowStack.IsOpen())
                {
                    //dev_display (ImageOUT)
                }
                hv_FileHandle.Dispose();
                HOperatorSet.OpenFile(hv_txtfile, "output", out hv_FileHandle);
                HTuple end_val147 = hv_Number;
                HTuple step_val147 = 1;
                for (hv_Index2 = 1; hv_Index2.Continue(end_val147, step_val147); hv_Index2 = hv_Index2.TupleAdd(step_val147))
                {
                    ho_ObjectSelected.Dispose();
                    HOperatorSet.SelectObj(ho_ConnectedRegions2, out ho_ObjectSelected, hv_Index2);
                    hv_Row_NG.Dispose(); hv_Column_NG.Dispose(); hv_Radius_NG.Dispose();
                    HOperatorSet.SmallestCircle(ho_ObjectSelected, out hv_Row_NG, out hv_Column_NG,
                        out hv_Radius_NG);
                    //disp_circle (WindowHandleOut, Row_NG, Column_NG, Radius_NG)

                    hv_x.Dispose();
                    hv_x = new HTuple(hv_Row_NG);
                    hv_y.Dispose();
                    hv_y = new HTuple(hv_Column_NG);
                    hv_r.Dispose();
                    hv_r = new HTuple(hv_Radius_NG);
                   /* if (hv_x>0|| hv_y>0|| hv_r>0)
                    {
                        HalconHelp.disp_message(hv_WindowHandle,  $"X:{hv_x},Y:{hv_y},Z:{hv_r}","image",
                20+ hv_Index2*20, 40, "red", "true");
                    }*/
                    
                    HOperatorSet.FwriteString(hv_FileHandle, (((("   " + hv_x) + "   ") + hv_y) + "   ") + hv_r);
                    HOperatorSet.FnewLine(hv_FileHandle);

                }
                ho_imgs.Dispose();
                ho_imgParts.Dispose();
                ho_imgsOut.Dispose();
                ho_ImageOUT.Dispose();
                ho_Image.Dispose();
                ho_ROI_0.Dispose();
                ho_ImageRed_0.Dispose();
                ho_Regions2.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionClosing.Dispose();
                ho_Rectangle.Dispose();
                ho_ROI_1.Dispose();
                ho_ImageRed_1.Dispose();
                ho_Region.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_RegionUnion1.Dispose();
                ho_Rectangle1.Dispose();
                ho_Image_joint.Dispose();
                ho_ROI_3.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImageMedian.Dispose();
                ho_ImageSub.Dispose();
                ho_Regions1.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ImagePart.Dispose();
                ho_Rectangle2.Dispose();
                ho_ImageReduced2.Dispose();
                ho_ImageOUT_Reduced.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_ObjectSelected.Dispose();

                hv_Width_IN.Dispose();
                hv_Height_IN.Dispose();
                hv_DD_2D_front.Dispose();
                hv_DD_2D_behind.Dispose();
                hv_Height.Dispose();
                hv_Width.Dispose();
                hv_I_W.Dispose();
                hv_I_H.Dispose();
                hv_I_Length.Dispose();
                hv_DD_Length_out.Dispose();
                hv_Files.Dispose();
                hv_Index.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();
                hv_Column21.Dispose();
                hv_A.Dispose();
                hv_B.Dispose();
                hv_DD_Length.Dispose();
                hv_DD_2D_front_pix.Dispose();
                hv_DD_2D_behind_pix.Dispose();
                hv_Index1.Dispose();
                hv_flaw_length_f.Dispose();
                hv_flaw_length_b.Dispose();
                hv_Rows_1.Dispose();
                hv_Columns_1.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_Grayvals.Dispose();
                hv_Rows_2.Dispose();
                hv_Columns_2.Dispose();
                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_AA.Dispose();
                hv_Number.Dispose();
                hv_FileHandle.Dispose();
                hv_Index2.Dispose();
                hv_Row_NG.Dispose();
                hv_Column_NG.Dispose();
                hv_Radius_NG.Dispose();
                hv_x.Dispose();
                hv_y.Dispose();
                hv_r.Dispose();
                return ;
            }
            catch (HalconException HDevExpDefaultException)
            {

                LogManager.Error.WriteLog($"2D图片拼接失败，第{hv_Index}张拼接失败,错误原因：{HDevExpDefaultException}");
                ho_imgs.Dispose();
                ho_imgParts.Dispose();
                ho_imgsOut.Dispose();
                ho_ImageOUT.Dispose();
                ho_Image.Dispose();
                ho_ROI_0.Dispose();
                ho_ImageRed_0.Dispose();
                ho_Regions2.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionClosing.Dispose();
                ho_Rectangle.Dispose();
                ho_ROI_1.Dispose();
                ho_ImageRed_1.Dispose();
                ho_Region.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_RegionUnion1.Dispose();
                ho_Rectangle1.Dispose();
                ho_Image_joint.Dispose();
                ho_ROI_3.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImageMedian.Dispose();
                ho_ImageSub.Dispose();
                ho_Regions1.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ImagePart.Dispose();
                ho_Rectangle2.Dispose();
                ho_ImageReduced2.Dispose();
                ho_ImageOUT_Reduced.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_ObjectSelected.Dispose();

                hv_Width_IN.Dispose();
                hv_Height_IN.Dispose();
                hv_DD_2D_front.Dispose();
                hv_DD_2D_behind.Dispose();
                hv_Height.Dispose();
                hv_Width.Dispose();
                hv_I_W.Dispose();
                hv_I_H.Dispose();
                hv_I_Length.Dispose();
                hv_DD_Length_out.Dispose();
                hv_Files.Dispose();
                hv_Index.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();
                hv_Column21.Dispose();
                hv_A.Dispose();
                hv_B.Dispose();
                hv_DD_Length.Dispose();
                hv_DD_2D_front_pix.Dispose();
                hv_DD_2D_behind_pix.Dispose();
                hv_Index1.Dispose();
                hv_flaw_length_f.Dispose();
                hv_flaw_length_b.Dispose();
                hv_Rows_1.Dispose();
                hv_Columns_1.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_Grayvals.Dispose();
                hv_Rows_2.Dispose();
                hv_Columns_2.Dispose();
                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_AA.Dispose();
                hv_Number.Dispose();
                hv_FileHandle.Dispose();
                hv_Index2.Dispose();
                hv_Row_NG.Dispose();
                hv_Column_NG.Dispose();
                hv_Radius_NG.Dispose();
                hv_x.Dispose();
                hv_y.Dispose();
                hv_r.Dispose();
            }
        }


        // Main procedure 
        /// <summary>
        /// 项目：DD_luhu
        /// </summary>
        /// <param name="windowHandle">HWindowControl窗口句柄</param>
        /// <param name="imagsPath">采图片dir</param>
        /// <param name="outImagePath">要输出的图片路径</param>
        /// <param name="txtPath">缺陷位置数据保存.txt</param>

        public void DoAction(HTuple windowHandle, string imagsPath, string outImagePath,string AllImg, string txtPath)
        {

            HTuple hv_sourcedir = new HTuple();
            HTuple hv_savedir = new HTuple(), hv_txtfile = new HTuple();
            HTuple hv_imgParams = new HTuple();
            // Initialize local and output iconic variables 
            try
            {

                
                hv_sourcedir.Dispose();
                //hv_sourcedir = "E:/data/deliver/DD/DD123";
                hv_sourcedir = imagsPath;
                hv_savedir.Dispose();
                //hv_savedir = "E:";
                hv_savedir = outImagePath;
                hv_txtfile.Dispose();
                //hv_txtfile = "C:/Users/lh/Desktop/dd/defect_pos11.txt";
                hv_txtfile = txtPath;
                hv_imgParams.Dispose();
                hv_imgParams = new HTuple();
                hv_imgParams[0] = 954;
                hv_imgParams[1] = 1467;
                hv_imgParams[2] = 125;
                hv_imgParams[3] = 620;
                hv_imgParams[4] = 50000;
                hv_imgParams[5] = 15500;

                DD2Ddetect(windowHandle, hv_imgParams, hv_sourcedir, hv_savedir, AllImg, hv_txtfile);

            }
            catch (HalconException HDevExpDefaultException)
            {
                windowHandle.Dispose();
                hv_sourcedir.Dispose();
                hv_savedir.Dispose();
                hv_txtfile.Dispose();
                hv_imgParams.Dispose();
                throw new HalconException();
            }
            windowHandle.Dispose();
            hv_sourcedir.Dispose();
            hv_savedir.Dispose();
            hv_txtfile.Dispose();
            hv_imgParams.Dispose();
        }
    }
}




