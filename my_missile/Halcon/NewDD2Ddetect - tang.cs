using HalconDotNet;
using Missile;
using Missile.Halcon;
using System.IO;

namespace HalconDotNetDD2Ddetect
{
    public class NewDD2Ddetect
    {
        // Procedures 
        // Local procedures 
        public void DD2DdetectX(HTuple hv_WindowHandle, HTuple hv_imgParams, HTuple hv_sourcedir,
      out HTuple hv_defectInds, out HTuple hv_defectInfo, out HTuple hv_ifOk)
        {
            HObject ho_Image0 = null, ho_eImgs = null, ho_Image = null;
            HObject ho_TiledImage = null, ho_RectangleOut = null, ho_RectangleIn = null;
            HObject ho_RegionDifference = null, ho_ImageZoomed = null;

            // Local control variables 

            HTuple hv_Xstepmm = new HTuple(), hv_imgN = new HTuple();
            HTuple hv_NbyCir = new HTuple(), hv_imgmmW = new HTuple();
            HTuple hv_imgmmH = new HTuple(), hv_mmInDiam = new HTuple();
            HTuple hv_zoomfactor = new HTuple(), hv_Files = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_pixmm = new HTuple(), hv_imgMRowrange = new HTuple();
            HTuple hv_midWid = new HTuple(), hv_midRect = new HTuple();
            HTuple hv_Height_IN = new HTuple(), hv_Width_IN = new HTuple();
            HTuple hv_DD_2D_front = new HTuple(), hv_DD_2D_behind = new HTuple();
            HTuple hv_top = new HTuple(), hv_thre_Diaviation = new HTuple();
            HTuple hv_outradmin = new HTuple(), hv_defectRows = new HTuple();
            HTuple hv_defectCols = new HTuple(), hv_defectHeights = new HTuple();
            HTuple hv_defectWidths = new HTuple(), hv_OffsetRow = new HTuple();
            HTuple hv_Index = new HTuple(), hv_defectRows0 = new HTuple();
            HTuple hv_defectCols0 = new HTuple(), hv_defectHeights0 = new HTuple();
            HTuple hv_defectWidths0 = new HTuple(), hv_Index1 = new HTuple();
            HTuple hv_OffsetCol = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Col1 = new HTuple();
            HTuple hv_Col2 = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_Index2 = new HTuple(), hv_defHeight = new HTuple();
            HTuple hv_defWidth = new HTuple(), hv_recRow = new HTuple();
            HTuple hv_recCol = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image0);
            HOperatorSet.GenEmptyObj(out ho_eImgs);
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_TiledImage);
            HOperatorSet.GenEmptyObj(out ho_RectangleOut);
            HOperatorSet.GenEmptyObj(out ho_RectangleIn);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_ImageZoomed);
            hv_defectInds = new HTuple();
            hv_defectInfo = new HTuple();
            hv_ifOk = new HTuple();
            try
            {
                //************************Initialized
                //*Param Initialized
                //**拼接图片单张剪切区域赋值
                //imgParams := [Xstepmm,imgN,NbyCir,imgmmW, imgmmH,mmProductInnerDiam]
                //(function inner)
                hv_Xstepmm.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Xstepmm = hv_imgParams.TupleSelect(
                        0);
                }
                hv_imgN.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgN = hv_imgParams.TupleSelect(
                        1);
                }
                hv_NbyCir.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_NbyCir = hv_imgParams.TupleSelect(
                        2);
                }
                hv_imgmmW.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmW = hv_imgParams.TupleSelect(
                        3);
                }
                hv_imgmmH.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmH = hv_imgParams.TupleSelect(
                        4);
                }
                hv_mmInDiam.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_mmInDiam = hv_imgParams.TupleSelect(
                        5);
                }
                hv_zoomfactor.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_zoomfactor = hv_imgParams.TupleSelect(
                        6);
                }
                hv_ifOk.Dispose();
                hv_ifOk = 0;
                hv_Files.Dispose();
                HOperatorSet.ListFiles(hv_sourcedir, "files", out hv_Files);
                {
                    HTuple ExpTmpOutVar_0;
                    HOperatorSet.TupleRegexpSelect(hv_Files, ".bmp", out ExpTmpOutVar_0);
                    hv_Files.Dispose();
                    hv_Files = ExpTmpOutVar_0;
                }

                if ((int)(new HTuple((new HTuple(hv_Files.TupleLength())).TupleGreater(0))) != 0)
                {
                    ho_Image0.Dispose();
                    HOperatorSet.ReadImage(out ho_Image0, hv_Files.TupleSelect(0));
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_Image0, out hv_Width, out hv_Height);
                }
                hv_pixmm.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_pixmm = hv_Height / hv_imgmmH;
                }
                hv_imgMRowrange.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgMRowrange = new HTuple();
                    hv_imgMRowrange[0] = 0;
                    hv_imgMRowrange = hv_imgMRowrange.TupleConcat(hv_Xstepmm * hv_pixmm);
                }
                //裁剪，只留中间段
                hv_midWid.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_midWid = ((hv_mmInDiam * 3.1415926) / hv_NbyCir) * (hv_Height / hv_imgmmH);
                }
                //gen_rectangle1 (ROI_0, 10, 746, 1942, 1850)
                hv_midRect.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_midRect = new HTuple();
                    hv_midRect[0] = 0;
                    hv_midRect = hv_midRect.TupleConcat((hv_Width / 2) - (hv_midWid / 2));
                    hv_midRect = hv_midRect.TupleConcat(hv_Height - 1);
                    hv_midRect = hv_midRect.TupleConcat((hv_Width / 2) + (hv_midWid / 2));
                }
                //Xmm=Xcam0Pos-XcamEPos=（imgN-1）*Xmmstep
                //Wlen?=(imgN-1)*Xstepmm+(imgERow-img0Row) *pixmm
                //4、img0Rowrange:  img0Row- imgH
                //5、imgERowrange: 0-imgERow

                //***贴胶区域赋值
                hv_Height_IN.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Height_IN = hv_Xstepmm * hv_pixmm;
                }
                hv_Width_IN.Dispose();
                hv_Width_IN = 954;
                hv_DD_2D_front.Dispose();
                hv_DD_2D_front = 125;
                hv_DD_2D_behind.Dispose();
                hv_DD_2D_behind = 620;
                //Height := imgParams[4]
                //Width := imgParams[5]
                //nPerCir := imgParams[6]
                //***通过Xmm总长（Xcam0Pos-XcamEndPos)/
                //top:= cut偏上true，or 偏下false
                hv_top.Dispose();
                hv_top = 0;
                //**************defect size
                hv_thre_Diaviation.Dispose();
                hv_thre_Diaviation = 30;
                hv_outradmin.Dispose();
                hv_outradmin = 100;
                //**************
                hv_defectInds.Dispose();
                hv_defectInds = new HTuple();
                hv_defectInfo.Dispose();
                hv_defectInfo = new HTuple();
                hv_defectRows.Dispose();
                hv_defectRows = new HTuple();
                hv_defectCols.Dispose();
                hv_defectCols = new HTuple();
                hv_defectHeights.Dispose();
                hv_defectHeights = new HTuple();
                hv_defectWidths.Dispose();
                hv_defectWidths = new HTuple();
                //***********************Main
                if ((int)(new HTuple((new HTuple(hv_Files.TupleLength())).TupleEqual(hv_imgN))) != 0)
                {
                    ho_eImgs.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_eImgs);
                    hv_OffsetRow.Dispose();
                    hv_OffsetRow = new HTuple();
                    HTuple end_val56 = hv_imgN - 1;
                    HTuple step_val56 = 1;
                    for (hv_Index = 0; hv_Index.Continue(end_val56, step_val56); hv_Index = hv_Index.TupleAdd(step_val56))
                    {
                        ho_Image.Dispose();
                        HOperatorSet.ReadImage(out ho_Image, hv_Files.TupleSelect((hv_imgN - 1) - hv_Index));
                        //defect detect
                        if ((int)((new HTuple((((hv_imgN - 1) - hv_Index)).TupleGreater(45))).TupleAnd(
                            new HTuple((((hv_imgN - 1) - hv_Index)).TupleLess(66)))) != 0)
                        {
                            //stop ()
                            hv_defectRows0.Dispose(); hv_defectCols0.Dispose(); hv_defectHeights0.Dispose(); hv_defectWidths0.Dispose();
                            defect2D(ho_Image, hv_thre_Diaviation, hv_outradmin, out hv_defectRows0,
                                out hv_defectCols0, out hv_defectHeights0, out hv_defectWidths0);
                            if ((int)(new HTuple((new HTuple(hv_defectRows0.TupleLength())).TupleGreater(
                                0))) != 0)
                            {
                                //defectInds := [defectInds,gen_tuple_const(|defectRows0|,Index)]
                                for (hv_Index1 = 0; (int)hv_Index1 <= (int)((new HTuple(hv_defectRows0.TupleLength()
                                    )) - 1); hv_Index1 = (int)hv_Index1 + 1)
                                {

                                    if ((int)((new HTuple((new HTuple((new HTuple(((hv_defectCols0.TupleSelect(
                                        hv_Index1))).TupleGreater((hv_Width / 2) - (hv_midWid / 2)))).TupleAnd(
                                        new HTuple(((hv_defectCols0.TupleSelect(hv_Index1))).TupleLess(
                                        (hv_Width / 2) + (hv_midWid / 2)))))).TupleAnd(new HTuple(((hv_defectRows0.TupleSelect(
                                        hv_Index1))).TupleGreater(hv_Height - (hv_Xstepmm * hv_pixmm)))))).TupleAnd(
                                        new HTuple(((hv_defectRows0.TupleSelect(hv_Index1))).TupleLess(
                                        hv_Xstepmm * hv_pixmm)))) != 0)
                                    {
                                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                        {
                                            {
                                                HTuple
                                                  ExpTmpLocalVar_defectInds = hv_defectInds.TupleConcat(
                                                    hv_Index);
                                                hv_defectInds.Dispose();
                                                hv_defectInds = ExpTmpLocalVar_defectInds;
                                            }
                                        }
                                        //defectInfo := [defectInfo,defectRows, defectCols, defectHeights, defectWidths]
                                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                        {
                                            {
                                                HTuple
                                                  ExpTmpLocalVar_defectRows = hv_defectRows.TupleConcat(
                                                    hv_defectRows0.TupleSelect(hv_Index1));
                                                hv_defectRows.Dispose();
                                                hv_defectRows = ExpTmpLocalVar_defectRows;
                                            }
                                        }
                                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                        {
                                            {
                                                HTuple
                                                  ExpTmpLocalVar_defectCols = hv_defectCols.TupleConcat(
                                                    hv_defectCols0.TupleSelect(hv_Index1));
                                                hv_defectCols.Dispose();
                                                hv_defectCols = ExpTmpLocalVar_defectCols;
                                            }
                                        }
                                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                        {
                                            {
                                                HTuple
                                                  ExpTmpLocalVar_defectHeights = hv_defectHeights.TupleConcat(
                                                    hv_defectHeights0.TupleSelect(hv_Index1));
                                                hv_defectHeights.Dispose();
                                                hv_defectHeights = ExpTmpLocalVar_defectHeights;
                                            }
                                        }
                                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                        {
                                            {
                                                HTuple
                                                  ExpTmpLocalVar_defectWidths = hv_defectWidths.TupleConcat(
                                                    hv_defectWidths0.TupleSelect(hv_Index1));
                                                hv_defectWidths.Dispose();
                                                hv_defectWidths = ExpTmpLocalVar_defectWidths;
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        //
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_eImgs, ho_Image, out ExpTmpOutVar_0);
                            ho_eImgs.Dispose();
                            ho_eImgs = ExpTmpOutVar_0;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_OffsetRow = hv_OffsetRow.TupleConcat(
                                    (hv_Xstepmm * hv_pixmm) * hv_Index);
                                hv_OffsetRow.Dispose();
                                hv_OffsetRow = ExpTmpLocalVar_OffsetRow;
                            }
                        }
                    }
                    //CompCubeLength (eImgs, imgParams, RowStart, RowEnd)
                    hv_OffsetCol.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_OffsetCol = HTuple.TupleGenConst(
                            hv_imgN, 0);
                    }

                    if ((int)(hv_top) != 0)
                    {
                        hv_Row1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row1 = HTuple.TupleGenConst(
                                hv_imgN, hv_imgMRowrange.TupleSelect(0));
                        }
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = new HTuple();
                            hv_Row2 = hv_Row2.TupleConcat(HTuple.TupleGenConst(
                                hv_imgN - 1, hv_imgMRowrange.TupleSelect(1)));
                            hv_Row2 = hv_Row2.TupleConcat(hv_Height);
                        }
                    }
                    else
                    {
                        hv_Row1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row1 = new HTuple();
                            hv_Row1[0] = 0;
                            hv_Row1 = hv_Row1.TupleConcat(HTuple.TupleGenConst(
                                hv_imgN - 1, hv_Height - (hv_imgMRowrange.TupleSelect(1))));
                        }
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = HTuple.TupleGenConst(
                                hv_imgN, hv_Height);
                        }
                    }
                    hv_Col1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Col1 = HTuple.TupleGenConst(
                            hv_imgN, hv_midRect.TupleSelect(1));
                    }
                    hv_Col2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Col2 = HTuple.TupleGenConst(
                            hv_imgN, hv_midRect.TupleSelect(3));
                    }
                    //stop ()

                    try
                    {
                        ho_TiledImage.Dispose();
                        HOperatorSet.TileImagesOffset(ho_eImgs, out ho_TiledImage, hv_OffsetRow,
                            hv_OffsetCol, hv_Row1, hv_Col1, hv_Row2, hv_Col2, hv_midWid, (hv_Xstepmm * ((hv_pixmm * hv_imgN) - 1)) + hv_Height);
                        //stop ()
                        hv_ifOk.Dispose();
                        hv_ifOk = 1;
                    }
                    // catch (Exception) 
                    catch (HalconException HDevExpDefaultException1)
                    {
                        HDevExpDefaultException1.ToHTuple(out hv_Exception);
                        //
                        hv_ifOk.Dispose();
                        hv_ifOk = 0;
                    }
                    //draw defect
                    for (hv_Index2 = 0; (int)hv_Index2 <= (int)((new HTuple(hv_defectInds.TupleLength()
                        )) - 1); hv_Index2 = (int)hv_Index2 + 1)
                    {
                        //defRow := defectRows[Index2]
                        //defCol := defectCols[Index2]
                        hv_defHeight.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_defHeight = (hv_defectHeights.TupleSelect(
                                hv_Index2)) + 10;
                        }
                        hv_defWidth.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_defWidth = (hv_defectWidths.TupleSelect(
                                hv_Index2)) + 10;
                        }
                        hv_recRow.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_recRow = ((hv_Height + ((((hv_defectInds.TupleSelect(
                                hv_Index2)) - 1) * hv_Xstepmm) * hv_pixmm)) + (hv_defectRows.TupleSelect(hv_Index2))) - (2 * (hv_Height - (hv_Xstepmm * hv_pixmm)));
                        }
                        hv_recCol.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_recCol = (hv_defectCols.TupleSelect(
                                hv_Index2)) - ((hv_Width / 2) - (hv_midWid / 2));
                        }
                        ho_RectangleOut.Dispose();
                        HOperatorSet.GenRectangle1(out ho_RectangleOut, hv_recRow - (hv_defHeight / 2),
                            hv_recCol - (hv_defWidth / 2), hv_recRow + (hv_defHeight / 2), hv_recCol + (hv_defWidth / 2));
                        ho_RectangleIn.Dispose();
                        HOperatorSet.GenRectangle1(out ho_RectangleIn, (hv_recRow - (hv_defHeight / 2)) + 3,
                            (hv_recCol - (hv_defWidth / 2)) + 3, (hv_recRow + (hv_defHeight / 2)) - 3, (hv_recCol + (hv_defWidth / 2)) - 3);
                        ho_RegionDifference.Dispose();
                        HOperatorSet.Difference(ho_RectangleOut, ho_RectangleIn, out ho_RegionDifference
                            );
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.PaintRegion(ho_RegionDifference, ho_TiledImage, out ExpTmpOutVar_0,
                                0, "fill");
                            ho_TiledImage.Dispose();
                            ho_TiledImage = ExpTmpOutVar_0;
                        }
                    }
                    //
                    //get_image_size (TiledImage, Width1, Height1)
                    ho_ImageZoomed.Dispose();
                    HOperatorSet.ZoomImageFactor(ho_TiledImage, out ho_ImageZoomed, hv_zoomfactor,
                        hv_zoomfactor, "constant");
                    HOperatorSet.WriteImage(ho_ImageZoomed, "bmp", 0, (hv_sourcedir + "/") + "tileX");
                    HalconHelp.ImageFitWindow(ho_ImageZoomed, hv_WindowHandle);
                    //dev_clear_obj (eImgs)
                    //dev_clear_obj (TiledImage)
                    //dev_clear_obj (ImageZoomed)
                }
                hv_defectInfo.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_defectInfo = (((((hv_defectRows.TupleConcat(
                        hv_defectCols))).TupleConcat(hv_defectHeights))).TupleConcat(hv_defectWidths)) / hv_pixmm;
                }
                //stop ()
                ho_Image0.Dispose();
                ho_eImgs.Dispose();
                ho_Image.Dispose();
                ho_TiledImage.Dispose();
                ho_RectangleOut.Dispose();
                ho_RectangleIn.Dispose();
                ho_RegionDifference.Dispose();
                ho_ImageZoomed.Dispose();

                hv_Xstepmm.Dispose();
                hv_imgN.Dispose();
                hv_NbyCir.Dispose();
                hv_imgmmW.Dispose();
                hv_imgmmH.Dispose();
                hv_mmInDiam.Dispose();
                hv_zoomfactor.Dispose();
                hv_Files.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_pixmm.Dispose();
                hv_imgMRowrange.Dispose();
                hv_midWid.Dispose();
                hv_midRect.Dispose();
                hv_Height_IN.Dispose();
                hv_Width_IN.Dispose();
                hv_DD_2D_front.Dispose();
                hv_DD_2D_behind.Dispose();
                hv_top.Dispose();
                hv_thre_Diaviation.Dispose();
                hv_outradmin.Dispose();
                hv_defectRows.Dispose();
                hv_defectCols.Dispose();
                hv_defectHeights.Dispose();
                hv_defectWidths.Dispose();
                hv_OffsetRow.Dispose();
                hv_Index.Dispose();
                hv_defectRows0.Dispose();
                hv_defectCols0.Dispose();
                hv_defectHeights0.Dispose();
                hv_defectWidths0.Dispose();
                hv_Index1.Dispose();
                hv_OffsetCol.Dispose();
                hv_Row1.Dispose();
                hv_Row2.Dispose();
                hv_Col1.Dispose();
                hv_Col2.Dispose();
                hv_Exception.Dispose();
                hv_Index2.Dispose();
                hv_defHeight.Dispose();
                hv_defWidth.Dispose();
                hv_recRow.Dispose();
                hv_recCol.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Image0.Dispose();
                ho_eImgs.Dispose();
                ho_Image.Dispose();
                ho_TiledImage.Dispose();
                ho_RectangleOut.Dispose();
                ho_RectangleIn.Dispose();
                ho_RegionDifference.Dispose();
                ho_ImageZoomed.Dispose();

                hv_Xstepmm.Dispose();
                hv_imgN.Dispose();
                hv_NbyCir.Dispose();
                hv_imgmmW.Dispose();
                hv_imgmmH.Dispose();
                hv_mmInDiam.Dispose();
                hv_zoomfactor.Dispose();
                hv_Files.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_pixmm.Dispose();
                hv_imgMRowrange.Dispose();
                hv_midWid.Dispose();
                hv_midRect.Dispose();
                hv_Height_IN.Dispose();
                hv_Width_IN.Dispose();
                hv_DD_2D_front.Dispose();
                hv_DD_2D_behind.Dispose();
                hv_top.Dispose();
                hv_thre_Diaviation.Dispose();
                hv_outradmin.Dispose();
                hv_defectRows.Dispose();
                hv_defectCols.Dispose();
                hv_defectHeights.Dispose();
                hv_defectWidths.Dispose();
                hv_OffsetRow.Dispose();
                hv_Index.Dispose();
                hv_defectRows0.Dispose();
                hv_defectCols0.Dispose();
                hv_defectHeights0.Dispose();
                hv_defectWidths0.Dispose();
                hv_Index1.Dispose();
                hv_OffsetCol.Dispose();
                hv_Row1.Dispose();
                hv_Row2.Dispose();
                hv_Col1.Dispose();
                hv_Col2.Dispose();
                hv_Exception.Dispose();
                hv_Index2.Dispose();
                hv_defHeight.Dispose();
                hv_defWidth.Dispose();
                hv_recRow.Dispose();
                hv_recCol.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void defect2D(HObject ho_Image, HTuple hv_thre_Diaviation, HTuple hv_outradmin,
       out HTuple hv_Rows, out HTuple hv_Cols, out HTuple hv_Heights, out HTuple hv_Widths)
        {




            // Local iconic variables 

            HObject ho_ImageMean, ho_RegionDynThresh, ho_ImageMedian;
            HObject ho_ImageSub, ho_ImageSub1, ho_Region, ho_ConnectedRegions1;
            HObject ho_SelectedRegions1, ho_RegionDilation, ho_ConnectedRegions;
            HObject ho_SelectedRegions;

            // Local control variables 

            HTuple hv_Width1 = new HTuple(), hv_Height1 = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Ratio = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageMean);
            HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
            HOperatorSet.GenEmptyObj(out ho_ImageMedian);
            HOperatorSet.GenEmptyObj(out ho_ImageSub);
            HOperatorSet.GenEmptyObj(out ho_ImageSub1);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            hv_Rows = new HTuple();
            hv_Cols = new HTuple();
            hv_Heights = new HTuple();
            hv_Widths = new HTuple();
            ho_ImageMean.Dispose();
            HOperatorSet.MeanImage(ho_Image, out ho_ImageMean, 50, 50);
            hv_Width1.Dispose(); hv_Height1.Dispose();
            HOperatorSet.GetImageSize(ho_ImageMean, out hv_Width1, out hv_Height1);
            ho_RegionDynThresh.Dispose();
            HOperatorSet.DynThreshold(ho_Image, ho_ImageMean, out ho_RegionDynThresh, 20,
                "light");
            ho_ImageMedian.Dispose();
            HOperatorSet.MedianImage(ho_ImageMean, out ho_ImageMedian, "square", 150, "mirrored");
            ho_ImageSub.Dispose();
            HOperatorSet.SubImage(ho_Image, ho_ImageMean, out ho_ImageSub, 1, 128);
            ho_ImageSub1.Dispose();
            HOperatorSet.SubImage(ho_Image, ho_ImageMedian, out ho_ImageSub1, 1, 128);
            //

            ho_Region.Dispose();
            HOperatorSet.Threshold(ho_ImageSub1, out ho_Region, 0, 128 - hv_thre_Diaviation);
            ho_ConnectedRegions1.Dispose();
            HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions1);
            ho_SelectedRegions1.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, "outer_radius",
                "and", hv_outradmin, hv_Width1.TupleMax2(hv_Height1));
            ho_RegionDilation.Dispose();
            HOperatorSet.DilationRectangle1(ho_SelectedRegions1, out ho_RegionDilation, 77,
                77);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_RegionDilation, out ho_ConnectedRegions);
            ho_SelectedRegions.Dispose();
            HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions, "max_area",
                70);
            hv_Area.Dispose(); hv_Rows.Dispose(); hv_Cols.Dispose();
            HOperatorSet.AreaCenter(ho_SelectedRegions, out hv_Area, out hv_Rows, out hv_Cols);
            hv_Heights.Dispose(); hv_Widths.Dispose(); hv_Ratio.Dispose();
            HOperatorSet.HeightWidthRatio(ho_SelectedRegions, out hv_Heights, out hv_Widths,
                out hv_Ratio);
            //Rows := [Row, Column,Height, Width]
            ho_ImageMean.Dispose();
            ho_RegionDynThresh.Dispose();
            ho_ImageMedian.Dispose();
            ho_ImageSub.Dispose();
            ho_ImageSub1.Dispose();
            ho_Region.Dispose();
            ho_ConnectedRegions1.Dispose();
            ho_SelectedRegions1.Dispose();
            ho_RegionDilation.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();

            hv_Width1.Dispose();
            hv_Height1.Dispose();
            hv_Area.Dispose();
            hv_Ratio.Dispose();

            return;
        }
        public void DD2DdetectY(HTuple hv_WindowHandle, HTuple hv_imgParams, HTuple hv_sourcedir,
      HTuple hv_subdir, HTuple hv_ImagePath, out HTuple hv_defectInfo, out HTuple hv_ifOk)
        {
            HObject ho_Imaget = null, ho_Image0 = null, ho_imgs = null;
            HObject ho_Image = null, ho_TiledImgAll = null;
            HTuple hv_Xstepmm = new HTuple(), hv_imgN = new HTuple();
            HTuple hv_NbyCir = new HTuple(), hv_imgmmW = new HTuple();
            HTuple hv_imgmmH = new HTuple(), hv_mmInDiam = new HTuple();
            HTuple hv_zoomfactor = new HTuple(), hv_Files = new HTuple();
            HTuple hv_Index = new HTuple(), hv_FileExists = new HTuple();
            HTuple hv_Files1 = new HTuple(), hv_tileXSelected = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_cols = new HTuple(), hv_Index2 = new HTuple();
            HTuple hv_rows0 = new HTuple(), hv_oParams = new HTuple();
            HTuple hv_MSecond = new HTuple(), hv_Second = new HTuple();
            HTuple hv_Minute = new HTuple(), hv_Hour = new HTuple();
            HTuple hv_Day = new HTuple(), hv_YDay = new HTuple(), hv_Month = new HTuple();
            HTuple hv_Year = new HTuple(), hv_AA = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_WindowHandle1 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Imaget);
            HOperatorSet.GenEmptyObj(out ho_Image0);
            HOperatorSet.GenEmptyObj(out ho_imgs);
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_TiledImgAll);
            hv_defectInfo = new HTuple();
            hv_ifOk = new HTuple();
            try
            {
                hv_Xstepmm.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Xstepmm = hv_imgParams.TupleSelect(
                        0);
                }
                hv_imgN.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgN = hv_imgParams.TupleSelect(
                        1);
                }
                hv_NbyCir.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_NbyCir = hv_imgParams.TupleSelect(
                        2);
                }
                hv_imgmmW.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmW = hv_imgParams.TupleSelect(
                        3);
                }
                hv_imgmmH.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmH = hv_imgParams.TupleSelect(
                        4);
                }
                hv_mmInDiam.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_mmInDiam = hv_imgParams.TupleSelect(
                        5);
                }
                hv_zoomfactor.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_zoomfactor = hv_imgParams.TupleSelect(
                        6);
                }
                hv_ifOk.Dispose();
                hv_ifOk = 0;
                //************
                //sourcedir+'/'+'tileX'
                hv_Files.Dispose();
                hv_Files = new HTuple();
                int s = ((new HTuple(hv_subdir.TupleLength())));
                for (hv_Index = 1; (int)hv_Index <= s; hv_Index = (int)hv_Index + 1)
                {

                    hv_FileExists.Dispose();
                    string paths = Path.Combine(hv_sourcedir, (hv_subdir.TupleSelect(hv_Index-1)), "tileX.jpg");
                    HOperatorSet.FileExists(paths,
                        out hv_FileExists);
                    if ((int)(hv_FileExists) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_Files = hv_Files.TupleConcat(
                                    paths);
                                hv_Files.Dispose();
                                hv_Files = ExpTmpLocalVar_Files;
                            }
                        }
                    }
                    else
                    {
                        hv_Files1.Dispose();
                        HOperatorSet.ListFiles(hv_sourcedir + (hv_subdir.TupleSelect(hv_Index)),
                            "files", out hv_Files1);
                        hv_tileXSelected.Dispose();
                        HOperatorSet.TupleRegexpSelect(hv_Files1, "tileX", out hv_tileXSelected);
                        if ((int)(new HTuple((new HTuple(hv_tileXSelected.TupleLength())).TupleGreater(
                            0))) != 0)
                        {
                            ho_Imaget.Dispose();
                            HOperatorSet.ReadImage(out ho_Imaget, hv_tileXSelected.TupleSelect(0));
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                {
                                    HTuple
                                      ExpTmpLocalVar_Files = hv_Files.TupleConcat(
                                        hv_tileXSelected.TupleSelect(0));
                                    hv_Files.Dispose();
                                    hv_Files = ExpTmpLocalVar_Files;
                                }
                            }
                        }
                    }
                }
                //stop ()
                if ((int)(new HTuple((new HTuple(hv_Files.TupleLength())).TupleGreater(0))) != 0)
                {
                    ho_Image0.Dispose();
                    HOperatorSet.ReadImage(out ho_Image0, hv_Files.TupleSelect(0));
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_Image0, out hv_Width, out hv_Height);
                }
                //pixmm := Height/imgmmH
                //* imgMRowrange := [0,Xstepmm *pixmm]
                //裁剪，只留中间段
                //midWid := mmInDiam*3.1415926/NbyCir*(Height/imgmmH)
                //gen_rectangle1 (ROI_0, 10, 746, 1942, 1850)
                //midRect := [0, Width/2-midWid/2, Height-1, Width/2+midWid/2]
                //Xmm=Xcam0Pos-XcamEPos=（imgN-1）*Xmmstep
                //Wlen?=(imgN-1)*Xstepmm+(imgERow-img0Row) *pixmm
                //4、img0Rowrange:  img0Row- imgH
                //5、imgERowrange: 0-imgERow

                //Height := imgParams[4]
                //Width := imgParams[5]
                //nPerCir := imgParams[6]
                //***通过Xmm总长（Xcam0Pos-XcamEndPos)/

                //***********************Main
                //***采集图片
                hv_cols.Dispose();
                hv_cols = new HTuple();
                if ((int)(new HTuple((new HTuple(hv_Files.TupleLength())).TupleEqual(hv_NbyCir))) != 0)
                {
                    ho_imgs.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_imgs);
                    HTuple end_val51 = hv_NbyCir - 1;
                    HTuple step_val51 = 1;
                    for (hv_Index2 = 0; hv_Index2.Continue(end_val51, step_val51); hv_Index2 = hv_Index2.TupleAdd(step_val51))
                    {
                        ho_Image.Dispose();
                        HOperatorSet.ReadImage(out ho_Image, hv_Files.TupleSelect(end_val51-hv_Index2));
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_imgs, ho_Image, out ExpTmpOutVar_0);
                            ho_imgs.Dispose();
                            ho_imgs = ExpTmpOutVar_0;
                            
                        }
                        //rows := [rows,RowStart]
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_cols = hv_cols.TupleConcat(
                                    hv_Index2 * hv_Width);
                                hv_cols.Dispose();
                                hv_cols = ExpTmpLocalVar_cols;
                            }
                        }
                        //stop ()
                    }
                }
                hv_rows0.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_rows0 = HTuple.TupleGenConst(
                        hv_NbyCir, 0);
                }
                hv_oParams.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_oParams = HTuple.TupleGenConst(
                        hv_NbyCir, -1);
                }
                try
                {
                    ho_TiledImgAll.Dispose();
                    HOperatorSet.TileImagesOffset(ho_imgs, out ho_TiledImgAll, hv_rows0, hv_cols,
                        hv_oParams, hv_oParams, hv_oParams, hv_oParams, hv_Width * hv_NbyCir, hv_Height);
                    HalconHelp.ImageFitWindow(ho_TiledImgAll, hv_WindowHandle);
                    //*********保存图片
                    hv_MSecond.Dispose(); hv_Second.Dispose(); hv_Minute.Dispose(); hv_Hour.Dispose(); hv_Day.Dispose(); hv_YDay.Dispose(); hv_Month.Dispose(); hv_Year.Dispose();
                    HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute,
                        out hv_Hour, out hv_Day, out hv_YDay, out hv_Month, out hv_Year);
                   
                    HOperatorSet.WriteImage(ho_TiledImgAll, "bmp", 0, hv_ImagePath);
                    hv_ifOk.Dispose();
                    hv_ifOk = 1;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_ifOk.Dispose();
                    hv_ifOk = 0;
                }
                ho_imgs.Dispose();

               /* HOperatorSet.SetWindowAttr("background_color", "black");
                HOperatorSet.OpenWindow(0, 0, (hv_Width * hv_NbyCir) / 32, hv_Height / 32, 0, "visible", "", out hv_WindowHandle1);
                HDevWindowStack.Push(hv_WindowHandle1);
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_TiledImgAll, HDevWindowStack.GetActive());
                }*/
                // stop(...); only in hdevelop
                ho_TiledImgAll.Dispose();
                ho_Imaget.Dispose();
                ho_Image0.Dispose();
                ho_imgs.Dispose();
                ho_Image.Dispose();
                ho_TiledImgAll.Dispose();

                hv_Xstepmm.Dispose();
                hv_imgN.Dispose();
                hv_NbyCir.Dispose();
                hv_imgmmW.Dispose();
                hv_imgmmH.Dispose();
                hv_mmInDiam.Dispose();
                hv_zoomfactor.Dispose();
                hv_Files.Dispose();
                hv_Index.Dispose();
                hv_FileExists.Dispose();
                hv_Files1.Dispose();
                hv_tileXSelected.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cols.Dispose();
                hv_Index2.Dispose();
                hv_rows0.Dispose();
                hv_oParams.Dispose();
                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_AA.Dispose();
                hv_Exception.Dispose();
                hv_WindowHandle1.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Imaget.Dispose();
                ho_Image0.Dispose();
                ho_imgs.Dispose();
                ho_Image.Dispose();
                ho_TiledImgAll.Dispose();

                hv_Xstepmm.Dispose();
                hv_imgN.Dispose();
                hv_NbyCir.Dispose();
                hv_imgmmW.Dispose();
                hv_imgmmH.Dispose();
                hv_mmInDiam.Dispose();
                hv_zoomfactor.Dispose();
                hv_Files.Dispose();
                hv_Index.Dispose();
                hv_FileExists.Dispose();
                hv_Files1.Dispose();
                hv_tileXSelected.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cols.Dispose();
                hv_Index2.Dispose();
                hv_rows0.Dispose();
                hv_oParams.Dispose();
                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_AA.Dispose();
                hv_Exception.Dispose();
                hv_WindowHandle1.Dispose();

                throw HDevExpDefaultException;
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
        public void DoAction(HTuple windowHandle, string imagsPath, out int[] hv_defInds, out double[] hv_defInfo)
        {
            ///<param name="hv_defInds"></param>
            ///<summary "每列的每个缺陷对应的图片号,单个<71">/<summary>
            ///
            hv_defInds = new int[2048];
            ///<param name="hv_defInfo"></param>
            ///<summary "每列的每个缺陷在对应的图片中坐标X/Y,以及height(X方向),width(Y方向)">/<summary>
            ///
            hv_defInfo = new double[4096];
            // Local iconic variables 

            // Local control variables 

            //HTuple hv_WindowHandle = new HTuple();
            
            HTuple hv_sourcedir = new HTuple();
            HTuple hv_imgParams = new HTuple();
            HTuple hv_Index = new HTuple(), hv_defectInfo = new HTuple();
            HTuple hv_ifOk = new HTuple();
            HTuple hv_defectInds = new HTuple();
            // Initialize local and output iconic variables 
            try
            {

                
                hv_sourcedir.Dispose();
                //hv_sourcedir = "E:/data/deliver/DD/DD123";
                hv_sourcedir = imagsPath; 
                //param
                hv_imgParams.Dispose();
                hv_imgParams = new HTuple();
                hv_imgParams[0] = 23;
                hv_imgParams[1] = Form1.formula_Field.拍照次数2D;
                hv_imgParams[2] = Form1.formula_Field.筒体旋转次数;
                hv_imgParams[3] = 35;
                hv_imgParams[4] = 25.246753;
                hv_imgParams[5] = 153;
                hv_imgParams[6] = 0.0625;
                //subdir names
              
                hv_defectInfo.Dispose(); hv_ifOk.Dispose(); hv_defectInds.Dispose();
                DD2DdetectX(windowHandle, hv_imgParams, hv_sourcedir , out hv_defectInds, out hv_defectInfo, out hv_ifOk);
                hv_defInds = hv_defectInds;
                hv_defInfo = hv_defectInfo;
            }
            catch (HalconException HDevExpDefaultException)
            {
                hv_sourcedir.Dispose();
                hv_imgParams.Dispose();
                throw HDevExpDefaultException;
            }
            hv_sourcedir.Dispose();
            hv_imgParams.Dispose();
        }
        public void DoActionAll(HTuple windowHandle, string imagsPathAll,string ImagePath, string[] subdir)
        {
            //HTuple hv_WindowHandle = new HTuple();
            HTuple hv_sourcedir = new HTuple();
            HTuple hv_imgParams = new HTuple(), hv_subdir = new HTuple();
            HTuple hv_Index = new HTuple(), hv_defectInfo = new HTuple();
            HTuple hv_ifOk = new HTuple(), hv_defectInfoAll = new HTuple();
            HTuple hv_ifOk1 = new HTuple();
            HTuple hv_sub = new HTuple();
            // Initialize local and output iconic variables 
            try
            {
                hv_sourcedir.Dispose();
                hv_sourcedir = imagsPathAll;
                //param
                hv_sub.Dispose();
                hv_sub = subdir;
                hv_imgParams.Dispose();
                hv_imgParams = new HTuple();
                hv_imgParams[0] = 23;
                hv_imgParams[1] = Form1.formula_Field.拍照次数2D;
                hv_imgParams[2] = Form1.formula_Field.筒体旋转次数;
                hv_imgParams[3] = 35;
                hv_imgParams[4] = 25;
                hv_imgParams[5] = 153;
                hv_imgParams[6] = 0.0625;
               
                hv_defectInfoAll.Dispose(); hv_ifOk1.Dispose();
                DD2DdetectY(windowHandle, hv_imgParams, hv_sourcedir, hv_sub, ImagePath, out hv_defectInfoAll,
                    out hv_ifOk1);
            }
            catch (HalconException HDevExpDefaultException)
            {
                hv_sourcedir.Dispose();
                hv_imgParams.Dispose();
                throw HDevExpDefaultException;
            }
            hv_sourcedir.Dispose();
            hv_sub.Dispose();
            hv_imgParams.Dispose();

        }



    }
}




