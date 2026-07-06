using Cam3DlistResult;
using HalconDotNet;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace HalconDotNetDD2Ddetect
{
    public class NewDD2Ddetect
    {
        /// <summary>
        /// 计算位置
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="hv_rect"></param>
        /// <param name="hv_thre"></param>
        /// <param name="mode"></param>
        /// <param name="outdata"></param>
        /// <returns></returns>
        public int MeasurePositon(string filename, int[] hv_rect, int[] hv_thre, int mode,
      out double[] outdata)
        {

            // Local iconic variables 
            HObject ho_Image, ho_Rectangle, ho_ImageReduced;
            HObject ho_Region1, ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_RegionOpening, ho_Rectangle2, ho_RegionIntersection;


            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple(), hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_Rectangle2);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            outdata = new double[] { 0 };
            try
            {
                ho_Image.Dispose();
                HOperatorSet.ReadImage(out ho_Image, filename);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle, hv_rect[0], hv_rect[1], hv_rect[2], hv_rect[3]);
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_Rectangle, out ho_ImageReduced);
                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced, out ho_Region1, hv_thre[0],
                    hv_thre[1]);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "height",
                    "and", 1300, 1500);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_SelectedRegions, out ho_RegionOpening, 7, 7);
                ho_Rectangle2.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle2, (hv_Height / 2) - 100, hv_rect[1], (hv_Height / 2) + 100, hv_rect[3]);
                ho_RegionIntersection.Dispose();
                HOperatorSet.Intersection(ho_Rectangle2, ho_RegionOpening, out ho_RegionIntersection
                    );
                if (mode == 0)
                {
                    hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                    HOperatorSet.InnerRectangle1(ho_RegionIntersection, out hv_Row1, out hv_Column1,
                        out hv_Row2, out hv_Column2);
                }
                if (mode == 1)
                {
                    hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                    HOperatorSet.SmallestRectangle1(ho_RegionIntersection, out hv_Row1, out hv_Column1,
                        out hv_Row2, out hv_Column2);
                }
                outdata = new double[] { hv_Row1.D, hv_Column1.D, hv_Row2.D, hv_Column2.D };
                ho_Image.Dispose();
                ho_Rectangle.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionOpening.Dispose();
                ho_Rectangle2.Dispose();
                ho_RegionIntersection.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                return 0;
            }
            catch (Exception)
            {
                ho_Image.Dispose();
                ho_Rectangle.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionOpening.Dispose();
                ho_Rectangle2.Dispose();
                ho_RegionIntersection.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                return -1;
                //throw;
            }



            //return;
        }

        // Procedures 
        // Local procedures
        //hv_detParams">包括[hv_outradmin,rectangularityMin,ratiomin,ratiomax]
        /// <summary>
        /// 缺陷识别特征要求
        /// </summary>
        /// <param name="threshold[low,up]"></param>
        /// <param name="dimsOut[outer_radius,height,width]"></param>
        /// <param name="dimsIn[inner_radius,height,width]"></param>
        /// <param name="rectangularity[min, max]"></param>
        /// <param name="circularity[min,max]"></param>
        /// <param name="hgt_wid_ratio[min,max]"></param>
        public struct structDefParams
        {
            public float[] threshold;       //[low,up]
            public float[] dimsOut;         //[outer_radius,height,width]
            public float[] dimsIn;          //[inner_radius,height,width]
            public float[] rectangularity;  //[min, max]
            public float[] circularity;     //[min,max]
            public float[] hgt_wid_ratio;   //[min,max]
            public int[] imgdim;            //[colmin,colmax]
        }
       /* public struct Defect2Dinfo
        {
            /// <summary>
            /// 
            /// </summary>
            public int numY;// 转
            public int numX;// X
            public float fRow;//图像行坐标
            public float fCol;//纵坐标
            public float fwidth;
            public float fheight;
            public float Xmm;//缺陷在 X方向 坐标
            public float Ymm;//缺陷在 Y方向 坐标
            public float Yangle;// Y  角度
            public float Xwidmm;// X  
            public float Yhgtmm; //高度
            //draw on allimg
            public float fRowDrE;// 
            public float fColDrE;
            public float fRowDrE_Zoom;
            public float fColDrE_Zoom;
            public float fwidth_Zoom;// 宽度  
            public float fheight_Zoom;
            public float fRowDrAll; //大图 
            public float fColDrAll;

        };*/
        #region Initial imgParams
        /// <summary>
        /// <para name="imgParams"></para>
        /// <summary "Xstepmm imgN NbyCir imgmmW imgmmH InDiam zoomfactor OutDiam offmm"
        /// </summary>
        private double[] imgParams; /*= new double[9]; { 62.08, 27, 12, 65, 43, 153, 0.0625, 160.5, 2.5};  */
        private structDefParams _defParam;
        private float[] holeCenter = new float[2];
        public structDefParams GetDefParams
        {
            set { this._defParam = value; }
        }
        #endregion
        public double[] ImgParams
        {
            get { return this.imgParams; }
            set {this.imgParams = value;}
        }
        /// <summary>
        /// 各取每列 No.2 No27 图片，计算 筒体前后边缘位置，+ 25*plc间距 imgParam[0] 合计
        /// </summary>
        /// <param name="hv_subdir"></param>
        /// <param name="hv_sourcedir"></param>
        /// <param name="hv_Distmm"></param>
        public void ComputeLength(HTuple hv_subdir, HTuple hv_sourcedir,
      out double[] hv_Distmm)
        {



            // Local iconic variables 

            HObject ho_ImageL = null, ho_ImageR = null;

            // Local control variables 

            HTuple hv_coloffs = new HTuple(), hv_Index1 = new HTuple();
            HTuple hv_Files = new HTuple(), hv_Width = new HTuple();
            HTuple hv_Height = new HTuple(), hv_ColLeft = new HTuple();
            HTuple hv_RightCol = new HTuple(), hv_coloffs1 = new HTuple();
            HTuple hv_Index2 = new HTuple(), hv_maxind = new HTuple();
            HTuple hv_minind = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageL);
            HOperatorSet.GenEmptyObj(out ho_ImageR);
            hv_Distmm = new double[2];
            try
            {
                hv_coloffs.Dispose();
                hv_coloffs = new HTuple();
                //colr := []
                //coll := []
                //
                for (hv_Index1 = 0; (int)hv_Index1 <= (int)((new HTuple(hv_subdir.TupleLength()
                    )) - 1); hv_Index1 = (int)hv_Index1 + 1)
                {
                    hv_Files.Dispose();
                    HOperatorSet.ListFiles(hv_sourcedir + (hv_subdir.TupleSelect(hv_Index1)), "files",
                        out hv_Files);
                    ho_ImageL.Dispose();
                    HOperatorSet.ReadImage(out ho_ImageL, hv_Files.TupleSelect(1));
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_ImageL, out hv_Width, out hv_Height);
                    hv_ColLeft.Dispose();
                    LeftEdge(ho_ImageL, (new HTuple(10)).TupleConcat(500), out hv_ColLeft);
                    //
                    hv_ColLeft.Dispose();
                    LeftEdge(ho_ImageL, ((hv_Height - 500)).TupleConcat(hv_Height - 10), out hv_ColLeft);
                    //******************
                    ho_ImageR.Dispose();
                    HOperatorSet.ReadImage(out ho_ImageR, hv_Files.TupleSelect(26));
                    hv_RightCol.Dispose();
                    RightEdge(ho_ImageR, (new HTuple(500)).TupleConcat(hv_Height - 500), out hv_RightCol);
                    //colr := [colr,max(ColrightE)]
                    //coll := [coll,min(ColleftE)]
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_coloffs = hv_coloffs.TupleConcat(
                                hv_RightCol - hv_ColLeft);
                            hv_coloffs.Dispose();
                            hv_coloffs = ExpTmpLocalVar_coloffs;
                        }
                    }
                    //stop ()
                }
                hv_coloffs1.Dispose();
                hv_coloffs1 = new HTuple(hv_coloffs);
                for (hv_Index2 = 0; (int)hv_Index2 <= 2; hv_Index2 = (int)hv_Index2 + 1)
                {
                    hv_maxind.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_maxind = hv_coloffs1.TupleFind(
                            hv_coloffs1.TupleMax());
                    }
                    hv_minind.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_minind = hv_coloffs1.TupleFind(
                            hv_coloffs1.TupleMin());
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_coloffs1 = hv_coloffs1.TupleRemove(
                                hv_maxind.TupleConcat(hv_minind));
                            hv_coloffs1.Dispose();
                            hv_coloffs1 = ExpTmpLocalVar_coloffs1;
                        }
                    }
                }
                //col0 := max(coloffs1)-min(coloffs1)
                
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    

                    hv_Distmm[0] = ((hv_coloffs1.TupleMean()
                    ) * (imgParams[3])) / hv_Width + 25 * imgParams[0];

                    hv_Distmm[1] = 0;
                }
                ho_ImageL.Dispose();
                ho_ImageR.Dispose();

                hv_coloffs.Dispose();
                hv_Index1.Dispose();
                hv_Files.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ColLeft.Dispose();
                hv_RightCol.Dispose();
                hv_coloffs1.Dispose();
                hv_Index2.Dispose();
                hv_maxind.Dispose();
                hv_minind.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageL.Dispose();
                ho_ImageR.Dispose();

                hv_coloffs.Dispose();
                hv_Index1.Dispose();
                hv_Files.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ColLeft.Dispose();
                hv_RightCol.Dispose();
                hv_coloffs1.Dispose();
                hv_Index2.Dispose();
                hv_maxind.Dispose();
                hv_minind.Dispose();

                //throw HDevExpDefaultException;
            }

        }
        public void Dispdefect2D(HWindow win, string fileName, List<Defect2Dinfo> defectInfos, int linewidth, bool ifNewImage)
        {
            //draw defect
            // Local iconic variables 
         
            // Local control variables 
            
            // Initialize local and output iconic variables             
                       
            int width = 0, height = 0;//创建变量用于接收图像尺寸
            HImage ho_TiledImage = new HImage();
            ho_TiledImage.ReadImage(fileName);
            ho_TiledImage.GetImageSize(out width, out height);//获取图像尺寸5052*17064
            win.SetPart(0, 0, height - 1, width - 1);//设置Halcon控件中图像的显示尺寸
            //HOperatorSet.OpenWindow(0, 0, height - 1, width - 1, windowHandle, "visible", "", out HTuple win);
            HOperatorSet.DispObj(ho_TiledImage, win);
            // temp regions for saveimg            
            HOperatorSet.GenEmptyRegion(out HObject ho_defectsRects);
            for (int i = 0; i < defectInfos.Count; i++)
            {
                
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    var defectinfo = defectInfos[i];
                    //public float fRowDrE;
                    //public float fColDrE;
                    //public float fRowDrE_Zoom;
                    //public float fColDrE_Zoom;
                    //public float fwidth_Zoom;
                    //public float fheight_Zoom;
                    //public float fRowDrAll;
                    //public float fColDrAll;
                    float defRow = defectinfo.fRowDrAll;
                    float defCol = defectinfo.fColDrAll;
                    float defHeight = defectinfo.fwidth_Zoom;
                    float defWidth = defectinfo.fheight_Zoom;

                    HOperatorSet.SetColor(win, "red");
                    HOperatorSet.SetDraw(win, "margin");
                    HOperatorSet.SetLineWidth(win, linewidth);                    
                    HObject ho_Rectangle=new HObject();
                    ho_Rectangle.Dispose();                   
                    HOperatorSet.GenRectangle1(out ho_Rectangle, defRow- defHeight/2, defCol- defWidth/2, defRow - defHeight / 2, defCol - defWidth / 2);
                    HOperatorSet.DispObj(ho_Rectangle, win);
                    ho_defectsRects.ConcatObj(ho_Rectangle);
                }
                
            }
            //save painted img_color
            if (ifNewImage)
            {
                //Graphics ghs = hWindowControl6.CreateGraphics();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HImage imgR = new HImage();
                    imgR=ho_TiledImage.CopyImage();
                    HImage imgB = new HImage();
                    imgB = ho_TiledImage.CopyImage();
                    HImage imgG = new HImage();
                    imgG = ho_TiledImage.CopyImage();
                    //

                    HOperatorSet.OverpaintRegion(imgR, ho_defectsRects, HTuple.TupleGenConst(defectInfos.Count, 255),"fill");
                    HOperatorSet.OverpaintRegion(imgG, ho_defectsRects, HTuple.TupleGenConst(defectInfos.Count, 0), "fill");
                    HOperatorSet.OverpaintRegion(imgB, ho_defectsRects, HTuple.TupleGenConst(defectInfos.Count, 0), "fill");
                    //
                    HObject multiImage=new HObject();
                    multiImage.Dispose();
                    HOperatorSet.Compose3(imgR, imgG, imgB, out multiImage);
                    string path = System.IO.Path.GetFullPath(fileName);
                    HOperatorSet.WriteImage(multiImage, "jpeg", 0, path+"Visula.jpg");

                }
                
            }
            



        }
        public void Compute2D(HObject ho_Image, HTuple hv_pixmm, out double[] Dim2D)
        {

            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Region = null, ho_ConnectedRegions = null;
            HObject ho_SelectedRegions = null, ho_RegionUnion1 = null, ho_RegionDilation = null;
            HObject ho_RegionUnion = null, ho_ConnectedRegions2 = null;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_UsedThreshold = new HTuple(), hv_Top = new HTuple();
            HTuple hv_Column11 = new HTuple(), hv_Down = new HTuple();
            HTuple hv_Column21 = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_Depth = new HTuple();
            HTuple hv_Index = new HTuple(), hv_Left = new HTuple();
            HTuple hv_Right = new HTuple(), hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            
            Dim2D = new double[2];
            try
            {
                //
                
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                try
                {
                    if ((int)(new HTuple(hv_Width.TupleLess(hv_Height))) != 0)
                    {
                        //
                        ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                        HOperatorSet.BinaryThreshold(ho_Image, out ho_Region, "max_separability",
                            "light", out hv_UsedThreshold);
                        ho_ConnectedRegions.Dispose();
                        HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                        //select_shape (ConnectedRegions, SelectedRegions, ['width','height'], 'and', [350,400], [Width,1200])
                        ho_SelectedRegions.Dispose();
                        HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "width",
                            "and", 350, hv_Width);
                        ho_RegionUnion1.Dispose();
                        HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion1);
                        hv_Top.Dispose(); hv_Column11.Dispose(); hv_Down.Dispose(); hv_Column21.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_RegionUnion1, out hv_Top, out hv_Column11,
                            out hv_Down, out hv_Column21);
                        //
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SelectShape(ho_SelectedRegions, out ExpTmpOutVar_0, "height",
                                "and", 400, 1200);
                            ho_SelectedRegions.Dispose();
                            ho_SelectedRegions = ExpTmpOutVar_0;
                        }
                        ho_RegionDilation.Dispose();
                        HOperatorSet.DilationRectangle1(ho_SelectedRegions, out ho_RegionDilation,
                            hv_Width, 1);
                        //closing_rectangle1 (SelectedRegions, RegionClosing, 100, 630)
                        //closing_rectangle1 (SelectedRegions, RegionClosing, Width, 20)

                        //connection (RegionDilation, ConnectedRegions1)
                        ho_RegionUnion.Dispose();
                        HOperatorSet.Union1(ho_RegionDilation, out ho_RegionUnion);
                        ho_ConnectedRegions2.Dispose();
                        HOperatorSet.Connection(ho_RegionUnion, out ho_ConnectedRegions2);
                        hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_ConnectedRegions2, out hv_Row1, out hv_Column1,
                            out hv_Row2, out hv_Column2);
                        if ((int)(new HTuple((new HTuple(hv_Row1.TupleLength())).TupleGreater(0))) != 0)
                        {
                            hv_Depth.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Depth = hv_Row1.TupleSelect(
                                    0);
                            }
                            for (hv_Index = 1; (int)hv_Index <= (int)((new HTuple(hv_Row1.TupleLength()
                                )) - 1); hv_Index = (int)hv_Index + 1)
                            {
                                //
                                //ColumnE := Column1[Index3-1]
                                if ((int)(new HTuple((((hv_Row1.TupleSelect(hv_Index)) - (hv_Row1.TupleSelect(
                                    hv_Index - 1)))).TupleGreater(700))) != 0)
                                {
                                    hv_Depth.Dispose();
                                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                    {
                                        hv_Depth = hv_Row1.TupleSelect(
                                            hv_Index);
                                    }
                                }
                            }

                            
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                Dim2D = (((hv_Down - hv_Top)).TupleConcat(
                                    hv_Depth - hv_Top)) * hv_pixmm;
                            }
                        }

                    }
                    else
                    {
                        ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                        HOperatorSet.BinaryThreshold(ho_Image, out ho_Region, "max_separability",
                            "light", out hv_UsedThreshold);
                        ho_ConnectedRegions.Dispose();
                        HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                        ho_SelectedRegions.Dispose();
                        HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "height",
                            "and", 350, hv_Height);
                        ho_RegionUnion1.Dispose();
                        HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion1);
                        hv_Row1.Dispose(); hv_Left.Dispose(); hv_Row2.Dispose(); hv_Right.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_RegionUnion1, out hv_Row1, out hv_Left,
                            out hv_Row2, out hv_Right);
                        //
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SelectShape(ho_SelectedRegions, out ExpTmpOutVar_0, "width",
                                "and", 400, 1200);
                            ho_SelectedRegions.Dispose();
                            ho_SelectedRegions = ExpTmpOutVar_0;
                        }
                        ho_RegionDilation.Dispose();
                        HOperatorSet.DilationRectangle1(ho_SelectedRegions, out ho_RegionDilation,
                            1, hv_Height);
                        ho_RegionUnion.Dispose();
                        HOperatorSet.Union1(ho_RegionDilation, out ho_RegionUnion);
                        ho_ConnectedRegions2.Dispose();
                        HOperatorSet.Connection(ho_RegionUnion, out ho_ConnectedRegions2);
                        hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_ConnectedRegions2, out hv_Row1, out hv_Column1,
                            out hv_Row2, out hv_Column2);
                        if ((int)(new HTuple((new HTuple(hv_Column1.TupleLength())).TupleGreater(
                            0))) != 0)
                        {
                            hv_Depth.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Depth = hv_Column1.TupleSelect(
                                    0);
                            }
                            for (hv_Index = 1; (int)hv_Index <= (int)((new HTuple(hv_Column1.TupleLength()
                                )) - 1); hv_Index = (int)hv_Index + 1)
                            {
                                //
                                //ColumnE := Column1[Index3-1]
                                if ((int)(new HTuple((((hv_Column1.TupleSelect(hv_Index)) - (hv_Column1.TupleSelect(
                                    hv_Index - 1)))).TupleGreater(700))) != 0)
                                {
                                    hv_Depth.Dispose();
                                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                    {
                                        hv_Depth = hv_Column1.TupleSelect(
                                            hv_Index);
                                    }
                                }
                            }

                            
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                Dim2D = (((hv_Right - hv_Left)).TupleConcat(
                                    hv_Depth - hv_Left)) * hv_pixmm;
                            }
                        }

                    }
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    //HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    
                    Dim2D = new double[2];
                }

                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion1.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionUnion.Dispose();
                ho_ConnectedRegions2.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_UsedThreshold.Dispose();
                hv_Top.Dispose();
                hv_Column11.Dispose();
                hv_Down.Dispose();
                hv_Column21.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Depth.Dispose();
                hv_Index.Dispose();
                hv_Left.Dispose();
                hv_Right.Dispose();
                hv_Exception.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion1.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionUnion.Dispose();
                ho_ConnectedRegions2.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_UsedThreshold.Dispose();
                hv_Top.Dispose();
                hv_Column11.Dispose();
                hv_Down.Dispose();
                hv_Column21.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Depth.Dispose();
                hv_Index.Dispose();
                hv_Left.Dispose();
                hv_Right.Dispose();
                hv_Exception.Dispose();

                //throw HDevExpDefaultException;
            }
        }
        public void DD2DdetectX(HTuple hv_WindowHandle, HTuple hv_numY, HTuple hv_sourcedir,out List<Defect2Dinfo> defectinfos, out bool ifOk)
        {
            
            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Image0 = null, ho_eImgs = null, ho_Image = null;
            HObject ho_TiledImage = null, ho_RectangleOut = null, ho_RectangleIn = null;
            HObject ho_RegionDifference = null, ho_ImageZoomed = null;
            

                    // Local control variables 

            HTuple hv_Xstepmm = new HTuple(), hv_imgN = new HTuple();
            HTuple hv_NbyCir = new HTuple(), hv_imgmmW = new HTuple();
            HTuple hv_imgmmH = new HTuple(), hv_mmInDiam = new HTuple();
            HTuple hv_zoomfactor = new HTuple(), hv_Files = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_pixmm = new HTuple(), hv_Xsteppix = new HTuple();
            HTuple hv_midRect = new HTuple(), hv_midHigh = new HTuple();
            HTuple hv_left = new HTuple(), hv_thre_Diaviation = new HTuple();
            HTuple hv_outradmin = new HTuple(), hv_defectRows = new HTuple();
            HTuple hv_defectCols = new HTuple(), hv_defectHeights = new HTuple();
            HTuple hv_defectWidths = new HTuple(), hv_OffsetCol = new HTuple();
            HTuple hv_Index = new HTuple(), hv_defectRows0 = new HTuple();
            HTuple hv_defectCols0 = new HTuple(), hv_defectHeights0 = new HTuple();
            HTuple hv_defectWidths0 = new HTuple(), hv_Index1 = new HTuple();
            HTuple hv_OffsetRow = new HTuple(), hv_Col1 = new HTuple();
            HTuple hv_Col2 = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Exception = new HTuple();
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
            defectinfos = new List<Defect2Dinfo>();
            
            
            ifOk = false;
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
                    //hv_Xstepmm = hv_imgParams.TupleSelect(0);
                    hv_Xstepmm = imgParams[0];
                }
                hv_imgN.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgN = imgParams[1];
                }
                hv_NbyCir.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_NbyCir = imgParams[2];
                }
                hv_imgmmW.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmW = imgParams[3];
                }
                hv_imgmmH.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmH = imgParams[4];
                }
                hv_mmInDiam.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_mmInDiam = imgParams[5];
                }
                hv_zoomfactor.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_zoomfactor = imgParams[6];
                }
                ////////////////////////////// tang20230719 同工件码情况下同名覆盖问题解决，根本解决之道：放到新文件夹为好，下次改
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HTuple rawfiles=new HTuple();
                    rawfiles.Dispose();
                    HOperatorSet.ListFiles(hv_sourcedir, "files", out rawfiles);

                    HTuple tilefileold = new HTuple();
                    tilefileold.Dispose();
                    HOperatorSet.TupleRegexpSelect(rawfiles, "tileX.*", out tilefileold);
                    if (tilefileold.TupleLength() > 0)
                    {
                        HOperatorSet.DeleteFile(tilefileold);
                    }
                    //HTuple isExist = new HTuple();
                    //isExist.Dispose();
                    //HOperatorSet.FileExists(tilefileold, out isExist);
                    //if ((int)isExist == 0)
                    //{
                    //    HOperatorSet.WriteImage(ho_ImageZoomed, "jpg", 0, (hv_sourcedir + "/") + "tileX");
                    //}


                }
                //////////////////////////////////////////
                hv_Files.Dispose();
                HOperatorSet.ListFiles(hv_sourcedir, "files", out hv_Files);
                {
                    HTuple ExpTmpOutVar_0;
                    HOperatorSet.TupleRegexpSelect(hv_Files, ".jpg", out ExpTmpOutVar_0);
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
                    hv_pixmm = hv_Width / hv_imgmmW*1.0;
                }
                hv_Xsteppix.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Xsteppix = hv_Xstepmm * hv_pixmm;
                }
                //裁剪，只留中间段
                //midWid := mmInDiam*3.1415926/NbyCir*(Width/imgmmW)
                //* midRect := [0, Width/2-midWid/2, Height-1, Width/2+midWid/2]
                hv_midHigh.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_midHigh = ((hv_mmInDiam * 3.1415926) / hv_NbyCir) * (hv_Height / hv_imgmmH);
                }
                hv_midRect.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_midRect = new HTuple();
                    hv_midRect = hv_midRect.TupleConcat((hv_Height / 2) - (hv_midHigh / 2));
                    hv_midRect = hv_midRect.TupleConcat((hv_Height / 2) + (hv_midHigh / 2));
                }
                //Xmm=Xcam0Pos-XcamEPos=（imgN-1）*Xmmstep
                //Wlen?=(imgN-1)*Xstepmm+(imgERow-img0Row) *pixmm
                //4、img0Rowrange:  img0Row- imgH
                //5、imgERowrange: 0-imgERow

                //***贴胶区域赋值
                //Height := imgParams[4]
                //Width := imgParams[5]
                //nPerCir := imgParams[6]
                //***通过Xmm总长（Xcam0Pos-XcamEndPos)/
                //top:= cut偏上true，or 偏下false
                //top := fasle
                //20MilionCamrea, left or right
                hv_left.Dispose();
                hv_left = 1;
                //**************defect size
                hv_thre_Diaviation.Dispose();
                hv_thre_Diaviation = 30;
                hv_outradmin.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_outradmin = 2.5 * hv_pixmm;
                }
                //**************
                
                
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
                    hv_OffsetCol.Dispose();
                    hv_OffsetCol = new HTuple();
                    HTuple end_val55 = hv_imgN - 1;
                    HTuple step_val55 = 1;
                    for (hv_Index = 0; hv_Index.Continue(end_val55, step_val55); hv_Index = hv_Index.TupleAdd(step_val55))
                    {
                        ho_Image.Dispose();
                        HOperatorSet.ReadImage(out ho_Image, hv_Files.TupleSelect(hv_Index));
                        //defect detect

                        if ((int)((new HTuple(((hv_Index)).TupleGreater(18))).TupleAnd(
                            new HTuple(((hv_Index)).TupleLess(25)))) != 0)
                        {
                            //stop ()
                            hv_defectRows0.Dispose(); hv_defectCols0.Dispose(); hv_defectHeights0.Dispose(); hv_defectWidths0.Dispose();
                            defect2D(ho_Image, /*hv_defParams, */out hv_defectRows0,
                                out hv_defectCols0, out hv_defectHeights0, out hv_defectWidths0);
                            if ((int)(new HTuple((new HTuple(hv_defectRows0.TupleLength())).TupleGreater(
                                0))) != 0)
                            {
                                //defectInds := [defectInds,gen_tuple_const(|defectRows0|,Index)]
                                for (hv_Index1 = 0; (int)hv_Index1 <= (int)((new HTuple(hv_defectRows0.TupleLength()
                                    )) - 1); hv_Index1 = (int)hv_Index1 + 1)
                                {


                                    if ((int)((new HTuple((new HTuple((new HTuple(((hv_defectRows0.TupleSelect(
                                        hv_Index1))).TupleGreater(hv_midRect.TupleSelect(0)))).TupleAnd(
                                        new HTuple(((hv_defectRows0.TupleSelect(hv_Index1))).TupleLess(
                                        hv_midRect.TupleSelect(1)))))).TupleAnd(new HTuple(((hv_defectCols0.TupleSelect(
                                        hv_Index1))).TupleGreater(hv_Width - hv_Xsteppix))))).TupleAnd(
                                        new HTuple(((hv_defectCols0.TupleSelect(hv_Index1))).TupleLess(
                                        hv_Xsteppix)))) != 0)
                                    {

                                        Defect2Dinfo _defect2dinfo = new Defect2Dinfo();
                                        _defect2dinfo.CurrentImgNum = hv_numY.I;
                                        _defect2dinfo.numY= hv_numY.I;
                                        _defect2dinfo.numX = hv_Index.I;
                                        _defect2dinfo.fRow = (float)hv_defectRows0.D;
                                        _defect2dinfo.fCol = (float)hv_defectCols0.D;
                                        _defect2dinfo.fheight = (float)hv_defectHeights0.D;
                                        _defect2dinfo.fwidth = (float)hv_defectWidths0.D;
                                        defectinfos.Add(_defect2dinfo);
                                        
                                       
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
                                  ExpTmpLocalVar_OffsetCol = hv_OffsetCol.TupleConcat(
                                    hv_Xsteppix * hv_Index);
                                hv_OffsetCol.Dispose();
                                hv_OffsetCol = ExpTmpLocalVar_OffsetCol;
                            }
                        }
                    }
                    //CompCubeLength (eImgs, imgParams, RowStart, RowEnd)
                    hv_OffsetRow.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_OffsetRow = HTuple.TupleGenConst(
                            hv_imgN, 0);
                    }
                    if ((int)(hv_left) != 0)
                    {
                        hv_Col1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col1 = HTuple.TupleGenConst(
                                hv_imgN, 0);
                        }
                        hv_Col2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col2 = new HTuple();
                            hv_Col2 = hv_Col2.TupleConcat(HTuple.TupleGenConst(
                                hv_imgN - 1, hv_Xsteppix));
                            hv_Col2 = hv_Col2.TupleConcat(hv_Width);
                        }
                    }
                    else
                    {
                        hv_Col1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col1 = new HTuple();
                            hv_Col1[0] = 0;
                            hv_Col1 = hv_Col1.TupleConcat(HTuple.TupleGenConst(
                                hv_imgN - 1, hv_Width - hv_Xsteppix));
                        }
                        hv_Col2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col2 = HTuple.TupleGenConst(
                                hv_imgN, hv_Width);
                        }
                    }
                    hv_Row1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Row1 = HTuple.TupleGenConst(
                            hv_imgN, hv_midRect.TupleSelect(0));
                    }
                    hv_Row2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Row2 = HTuple.TupleGenConst(
                            hv_imgN, hv_midRect.TupleSelect(1));
                    }
                    //stop ()

                    try
                    {
                        ho_TiledImage.Dispose();
                        HOperatorSet.TileImagesOffset(ho_eImgs, out ho_TiledImage, hv_OffsetRow,
                            hv_OffsetCol, hv_Row1, hv_Col1, hv_Row2, hv_Col2, (hv_Xsteppix * (hv_imgN - 1)) + hv_Width, hv_midHigh);
                        //stop ()
                        //{
                        //    HTuple hv_Width1 = new HTuple();
                        //    HTuple hv_Height1 = new HTuple(), hv_UsedThreshold = new HTuple();
                        //    HTuple hv_Row12 = new HTuple(), hv_Left = new HTuple();
                        //    HTuple hv_Row22 = new HTuple(), hv_Right = new HTuple();
                        //    HTuple hv_Row13 = new HTuple(), hv_Depth = new HTuple();
                        //    HTuple hv_Row23 = new HTuple(), hv_Column21 = new HTuple();
                        //    HTuple hv_Row11 = new HTuple(), hv_Column1 = new HTuple();
                        //    HTuple hv_Row21 = new HTuple(), hv_Column2 = new HTuple();
                        //    HTuple hv_Index3 = new HTuple();
                        //    hv_Width1.Dispose(); hv_Height1.Dispose();
                        //    HOperatorSet.GetImageSize(ho_TiledImage, out hv_Width1, out hv_Height1);
                        //    ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                        //    HOperatorSet.BinaryThreshold(ho_TiledImage, out ho_Region, "max_separability",
                        //        "light", out hv_UsedThreshold);
                        //    //threshold (TiledImage, Region1, 128, 255)
                        //    ho_ConnectedRegions1.Dispose();
                        //    HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions1);
                        //    ho_SelectedRegions2.Dispose();
                        //    HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions2,
                        //        "height", "and", hv_Height1 * 0.85, hv_Height1);
                        //    ho_RegionUnion1.Dispose();
                        //    HOperatorSet.Union1(ho_SelectedRegions2, out ho_RegionUnion1);
                        //    hv_Row12.Dispose(); hv_Left.Dispose(); hv_Row22.Dispose(); hv_Right.Dispose();
                        //    HOperatorSet.SmallestRectangle1(ho_RegionUnion1, out hv_Row12, out hv_Left,
                        //        out hv_Row22, out hv_Right);
                        //    ho_SelectedRegions.Dispose();
                        //    HOperatorSet.SelectShape(ho_SelectedRegions2, out ho_SelectedRegions, "width",
                        //        "and", 5472 * 0.6, 5472);
                        //    ho_RegionUnion.Dispose();
                        //    HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                        //    hv_Row13.Dispose(); hv_Depth.Dispose(); hv_Row23.Dispose(); hv_Column21.Dispose();
                        //    HOperatorSet.SmallestRectangle1(ho_RegionUnion, out hv_Row13, out hv_Depth,
                        //        out hv_Row23, out hv_Column21);
                        //    //*         dilation_rectangle1 (Region, RegionDilation, Width1, Height1)
                        //    //gen_rectangle1 (Rectangle, 0, 87900, Height1-1, 125000)
                        //    //*         reduce_domain (TiledImage, Rectangle, ImageReduced)
                        //    //*         threshold (ImageReduced, Region, 128, 255)
                        //    //connection (Region, ConnectedRegions)
                        //    //*         union1 (SelectedRegions1, RegionUnion)
                        //    if ((int)(new HTuple(((((hv_Depth - hv_Left)).TupleAbs())).TupleLess(5472))) != 0)
                        //    {
                        //        hv_Row11.Dispose(); hv_Column1.Dispose(); hv_Row21.Dispose(); hv_Column2.Dispose();
                        //        HOperatorSet.SmallestRectangle1(ho_SelectedRegions2, out hv_Row11, out hv_Column1,
                        //            out hv_Row21, out hv_Column2);
                        //        hv_Depth.Dispose();
                        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        //        {
                        //            hv_Depth = hv_Column1.TupleSelect(
                        //                hv_Index3);
                        //        }
                        //        for (hv_Index3 = 1; (int)hv_Index3 <= (int)((new HTuple(hv_Column1.TupleLength()
                        //            )) - 1); hv_Index3 = (int)hv_Index3 + 1)
                        //        {
                        //            //
                        //            //ColumnE := Column1[Index3-1]
                        //            if ((int)(new HTuple((((hv_Column1.TupleSelect(hv_Index3)) - (hv_Column1.TupleSelect(
                        //                hv_Index3 - 1)))).TupleGreater(5472))) != 0)
                        //            {
                        //                hv_Depth.Dispose();
                        //                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        //                {
                        //                    hv_Depth = hv_Column1.TupleSelect(
                        //                        hv_Index3);
                        //                }
                        //            }
                        //        }
                        //    }
                        //    hv_Dim2D.Dispose();
                        //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        //    {
                        //        hv_Dim2D = new HTuple();
                        //        hv_Dim2D = hv_Dim2D.TupleConcat(hv_Left / hv_pixmm);
                        //        hv_Dim2D = hv_Dim2D.TupleConcat(hv_Right / hv_pixmm);
                        //        hv_Dim2D = hv_Dim2D.TupleConcat(hv_Depth / hv_pixmm);

                        //    }
                        //}
                        

                        
                        
                        ifOk = true;
                    }
                    // catch (Exception) 
                    catch (HalconException HDevExpDefaultException1)
                    {
                        ifOk = false;
                        HDevExpDefaultException1.ToHTuple(out hv_Exception);
                        //
                    }
                    //draw defect
                    //for (hv_Index2 = 0; (int)hv_Index2 <= (int)((new HTuple(hv_defectInds.TupleLength()
                    //    )) - 1); hv_Index2 = (int)hv_Index2 + 1)
                    //{
                    //    hv_defHeight.Dispose();
                    //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    //    {
                    //        hv_defHeight = (hv_defectHeights.TupleSelect(
                    //            hv_Index2)) + 10;
                    //    }
                    //    hv_defWidth.Dispose();
                    //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    //    {
                    //        hv_defWidth = (hv_defectWidths.TupleSelect(
                    //            hv_Index2)) + 10;
                    //    }
                    //    hv_recRow.Dispose();
                    //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    //    {
                    //        hv_recRow = (hv_defectRows.TupleSelect(
                    //            hv_Index2)) - (hv_midRect.TupleSelect(0));
                    //    }
                    //    hv_recCol.Dispose();
                    //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    //    {
                    //        hv_recCol = ((hv_Width + (((hv_defectInds.TupleSelect(
                    //            hv_Index2)) - 1) * hv_Xsteppix)) + (hv_defectCols.TupleSelect(hv_Index2))) - (2 * (hv_Width - hv_Xsteppix));
                    //    }
                    //    ho_RectangleOut.Dispose();
                    //    HOperatorSet.GenRectangle1(out ho_RectangleOut, hv_recRow - (hv_defHeight / 2),
                    //        hv_recCol - (hv_defWidth / 2), hv_recRow + (hv_defHeight / 2), hv_recCol + (hv_defWidth / 2));
                    //    ho_RectangleIn.Dispose();
                    //    HOperatorSet.GenRectangle1(out ho_RectangleIn, (hv_recRow - (hv_defHeight / 2)) + 3,
                    //        (hv_recCol - (hv_defWidth / 2)) + 3, (hv_recRow + (hv_defHeight / 2)) - 3, (hv_recCol + (hv_defWidth / 2)) - 3);
                    //    ho_RegionDifference.Dispose();
                    //    HOperatorSet.Difference(ho_RectangleOut, ho_RectangleIn, out ho_RegionDifference
                    //        );
                    //    {
                    //        HObject ExpTmpOutVar_0;
                    //        HOperatorSet.PaintRegion(ho_RegionDifference, ho_TiledImage, out ExpTmpOutVar_0,
                    //            0, "fill");
                    //        ho_TiledImage.Dispose();
                    //        ho_TiledImage = ExpTmpOutVar_0;
                    //    }
                    //}
                    //
                    //get_image_size (TiledImage, Width1, Height1)
                    ho_ImageZoomed.Dispose();
                    HOperatorSet.ZoomImageFactor(ho_TiledImage, out ho_ImageZoomed, hv_zoomfactor,
                        hv_zoomfactor, "constant");
                    //tang 20230719  modify for: 删除同名tile.jpg
                    
                    
                    
                    HOperatorSet.WriteImage(ho_ImageZoomed, "jpg", 0, (hv_sourcedir + "/") + "tileX");


                    //dev_clear_obj (eImgs)
                    //dev_clear_obj (TiledImage)
                    //dev_clear_obj (ImageZoomed)
                }
                //hv_defectInfo.Dispose();
                //using (HDevDisposeHelper dh = new HDevDisposeHelper())
                //{
                //    hv_defectInfo = (((((hv_defectRows.TupleConcat(
                //        hv_defectCols))).TupleConcat(hv_defectHeights))).TupleConcat(hv_defectWidths)) / hv_pixmm;
                //}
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
                hv_Xsteppix.Dispose();
                hv_midRect.Dispose();
                hv_midHigh.Dispose();
                hv_left.Dispose();
                hv_thre_Diaviation.Dispose();
                hv_outradmin.Dispose();
                hv_defectRows.Dispose();
                hv_defectCols.Dispose();
                hv_defectHeights.Dispose();
                hv_defectWidths.Dispose();
                hv_OffsetCol.Dispose();
                hv_Index.Dispose();
                hv_defectRows0.Dispose();
                hv_defectCols0.Dispose();
                hv_defectHeights0.Dispose();
                hv_defectWidths0.Dispose();
                hv_Index1.Dispose();
                hv_OffsetRow.Dispose();
                hv_Col1.Dispose();
                hv_Col2.Dispose();
                hv_Row1.Dispose();
                hv_Row2.Dispose();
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
                hv_Xsteppix.Dispose();
                hv_midRect.Dispose();
                hv_midHigh.Dispose();
                hv_left.Dispose();
                hv_thre_Diaviation.Dispose();
                hv_outradmin.Dispose();
                hv_defectRows.Dispose();
                hv_defectCols.Dispose();
                hv_defectHeights.Dispose();
                hv_defectWidths.Dispose();
                hv_OffsetCol.Dispose();
                hv_Index.Dispose();
                hv_defectRows0.Dispose();
                hv_defectCols0.Dispose();
                hv_defectHeights0.Dispose();
                hv_defectWidths0.Dispose();
                hv_Index1.Dispose();
                hv_OffsetRow.Dispose();
                hv_Col1.Dispose();
                hv_Col2.Dispose();
                hv_Row1.Dispose();
                hv_Row2.Dispose();
                hv_Exception.Dispose();
                hv_Index2.Dispose();
                hv_defHeight.Dispose();
                hv_defWidth.Dispose();
                hv_recRow.Dispose();
                hv_recCol.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void defect2D(HObject ho_Image, /*float[] hv_detParams,*/
      out HTuple hv_Rows, out HTuple hv_Cols, out HTuple hv_Heights, out HTuple hv_Widths)
        {
            //hv_detParams  
            // Local iconic variables 

            HObject ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_Region1, ho_ImageReduced, ho_Regions, ho_SelectedRegions1;
            HObject ho_ConnectedRegions1, ho_RegionFillUp, ho_RegionUnion;
            HObject ho_SelectedRegions2;

            // Local control variables 

            HTuple hv_Width1 = new HTuple(), hv_Height1 = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Ratio = new HTuple();
            HTuple hv_UsedThreshold = new HTuple(), hv_Height2 = new HTuple();
            HTuple hv_Width2 = new HTuple(), hv_Ratio2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
            hv_Rows = new HTuple();
            hv_Cols = new HTuple();
            hv_Heights = new HTuple();
            hv_Widths = new HTuple();

            hv_Width1.Dispose(); hv_Height1.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width1, out hv_Height1);
            double pixmm = hv_Width1.D / imgParams[3];
            ho_Region1.Dispose(); hv_UsedThreshold.Dispose();
            HOperatorSet.BinaryThreshold(ho_Image, out ho_Region1, "max_separability", "dark",
                out hv_UsedThreshold);
            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(ho_Image, ho_Region1, out ho_ImageReduced);
            ho_Regions.Dispose();
            HOperatorSet.AutoThreshold(ho_ImageReduced, out ho_Regions, 2);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_Regions, out ho_ConnectedRegions);

            ho_SelectedRegions.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "outer_radius",
                "and", _defParam.dimsOut[0] * pixmm, (hv_Width1.TupleMin2(hv_Height1)) / 2);
            ho_RegionFillUp.Dispose();
            HOperatorSet.FillUp(ho_SelectedRegions, out ho_RegionFillUp);
            ho_RegionUnion.Dispose();
            HOperatorSet.Union1(ho_RegionFillUp, out ho_RegionUnion);
            ho_ConnectedRegions1.Dispose();
            HOperatorSet.Connection(ho_RegionUnion, out ho_ConnectedRegions1);
            //select_shape (RegionFillUp, SelectedRegions, 'inner_radius', 'and', outradmin/3, max2(Width1, Height1)/2)
            ho_SelectedRegions1.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, "rectangularity",
                "and", _defParam.rectangularity[0], 1.0);
            hv_Height2.Dispose(); hv_Width2.Dispose(); hv_Ratio2.Dispose();
            HOperatorSet.HeightWidthRatio(ho_SelectedRegions1, out hv_Height2, out hv_Width2,
                out hv_Ratio2);
            ho_SelectedRegions2.Dispose();
            HOperatorSet.SelectShape(ho_SelectedRegions1, out ho_SelectedRegions2, "ratio",
                "and", _defParam.hgt_wid_ratio[0], _defParam.hgt_wid_ratio[1]);
            //dilation_rectangle1 (SelectedRegions1, RegionDilation, 77, 77)
            //connection (RegionDilation, ConnectedRegions)
            //select_shape_std (ConnectedRegions, SelectedRegions, 'max_area', 70)
            hv_Area.Dispose(); hv_Rows.Dispose(); hv_Cols.Dispose();
            HOperatorSet.AreaCenter(ho_SelectedRegions2, out hv_Area, out hv_Rows, out hv_Cols);
            hv_Heights.Dispose(); hv_Widths.Dispose(); hv_Ratio.Dispose();
            HOperatorSet.HeightWidthRatio(ho_SelectedRegions2, out hv_Heights, out hv_Widths,
                out hv_Ratio);
            //Rows := [Row, Column,Height, Width]

            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();
            ho_Region1.Dispose();
            ho_ImageReduced.Dispose();
            ho_Regions.Dispose();
            ho_SelectedRegions1.Dispose();
            ho_ConnectedRegions1.Dispose();
            ho_RegionFillUp.Dispose();
            ho_RegionUnion.Dispose();
            ho_SelectedRegions2.Dispose();

            hv_Width1.Dispose();
            hv_Height1.Dispose();
            hv_Area.Dispose();
            hv_Ratio.Dispose();
            hv_UsedThreshold.Dispose();
            hv_Height2.Dispose();
            hv_Width2.Dispose();
            hv_Ratio2.Dispose();

            return;



        }


        public void DD2DdetectY(HTuple hv_WindowHandle, HTuple hv_sourcedir,
      HTuple hv_subdir, HTuple hv_ImagePath, out double[] Dim2D, out bool ifOk)
        {



            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Imaget = null, ho_Image0 = null, ho_imgs = null;
            HObject ho_Image = null, ho_TiledImgAll = null;

            // Local control variables 

            HTuple hv_Xstepmm = new HTuple(), hv_imgN = new HTuple();
            HTuple hv_NbyCir = new HTuple(), hv_imgmmW = new HTuple();
            HTuple hv_imgmmH = new HTuple(), hv_mmInDiam = new HTuple();
            HTuple hv_zoomfactor = new HTuple(), hv_Files = new HTuple();
            HTuple hv_Index = new HTuple(), hv_FileExists = new HTuple();
            HTuple hv_Files1 = new HTuple(), hv_tileXSelected = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_rows = new HTuple(), hv_Index2 = new HTuple();
            HTuple hv_cols = new HTuple(), hv_oParams = new HTuple();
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
            Dim2D = new double[2];
            ifOk = false;
            try
            {
                hv_Xstepmm.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Xstepmm = imgParams[0];
                }
                hv_imgN.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgN = imgParams[1];
                }
                hv_NbyCir.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_NbyCir = imgParams[2];
                }
                hv_imgmmW.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmW = imgParams[3];
                }
                hv_imgmmH.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_imgmmH = imgParams[4];
                }
                hv_mmInDiam.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_mmInDiam = imgParams[5];
                }
                hv_zoomfactor.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_zoomfactor = imgParams[6];
                }
                
                //************
                //sourcedir+'/'+'tileX'
                hv_Files.Dispose();
                hv_Files = new HTuple();
                int s = ((new HTuple(hv_subdir.TupleLength())));
                for (hv_Index = 1; (int)hv_Index <= s; hv_Index = (int)hv_Index + 1)
                {

                    hv_FileExists.Dispose();
                    string paths = Path.Combine(hv_sourcedir, (hv_subdir.TupleSelect(hv_Index - 1)), "tileX.jpg");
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

                //***********************Main
                //***采集图片
                hv_rows.Dispose();
                hv_rows = new HTuple();
                if ((int)(new HTuple((new HTuple(hv_Files.TupleLength())).TupleEqual(hv_NbyCir))) != 0)
                {
                    ho_imgs.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_imgs);
                    HTuple end_val36 = hv_NbyCir - 1;
                    HTuple step_val36 = 1;
                    for (hv_Index2 = 0; hv_Index2.Continue(end_val36, step_val36); hv_Index2 = hv_Index2.TupleAdd(step_val36))
                    {
                        ho_Image.Dispose();
                        HOperatorSet.ReadImage(out ho_Image, hv_Files.TupleSelect((hv_NbyCir - 1) - hv_Index2));
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_imgs, ho_Image, out ExpTmpOutVar_0);
                            ho_imgs.Dispose();
                            ho_imgs = ExpTmpOutVar_0;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_rows = hv_rows.TupleConcat(
                                    hv_Index2 * hv_Height);
                                hv_rows.Dispose();
                                hv_rows = ExpTmpLocalVar_rows;
                            }
                        }
                        //stop ()
                    }
                }
                hv_cols.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_cols = HTuple.TupleGenConst(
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
                    HOperatorSet.TileImagesOffset(ho_imgs, out ho_TiledImgAll, hv_rows, hv_cols,
                        hv_oParams, hv_oParams, hv_oParams, hv_oParams, hv_Width , hv_Height * hv_NbyCir);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.MirrorImage(ho_TiledImgAll, out ExpTmpOutVar_0, "row");
                        ho_TiledImgAll.Dispose();
                        ho_TiledImgAll = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.RotateImage(ho_TiledImgAll, out ExpTmpOutVar_0, 270, "constant");
                        ho_TiledImgAll.Dispose();
                        ho_TiledImgAll = ExpTmpOutVar_0;
                    }
                    
                    //*********保存图片
                    hv_MSecond.Dispose(); hv_Second.Dispose(); hv_Minute.Dispose(); hv_Hour.Dispose(); hv_Day.Dispose(); hv_YDay.Dispose(); hv_Month.Dispose(); hv_Year.Dispose();
                    HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute,
                        out hv_Hour, out hv_Day, out hv_YDay, out hv_Month, out hv_Year);
                    
                    HOperatorSet.WriteImage(ho_TiledImgAll, "jpeg", 0, hv_ImagePath);
                    
                    ifOk = true;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    //HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    
                    ifOk = false;
                }
                ho_imgs.Dispose();
                //

                try
                {
                    //Compute2D(ho_TiledImgAll, hv_imgmmW / 5472.0 * hv_zoomfactor * 1.066, out Dim2D);  tang0417  改为follow
                    ComputeLength(hv_subdir, hv_sourcedir, out Dim2D);
                }
                catch (System.Exception)
                {

                    //throw;
                    Dim2D[0] = 0;
                    Dim2D[1] = 0;
                }



                //stop ()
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
                hv_rows.Dispose();
                hv_Index2.Dispose();
                hv_cols.Dispose();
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
                hv_rows.Dispose();
                hv_Index2.Dispose();
                hv_cols.Dispose();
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
        public void DoAction(HTuple windowHandle, int numY,string imagsPath, out List<Defect2Dinfo> defectinfosGet)
        {
            ///<param name="hv_defInds"></param>
            ///<summary "每列的每个缺陷对应的图片号,单个<71">/<summary>
            ///
            //hv_defInds = new int[2048];
            ///<param name="hv_defInfo"></param>
            ///<summary "每列的每个缺陷在对应的图片中坐标X/Y,以及height(X方向),width(Y方向)">/<summary>
            ///
            //hv_defInfo = new double[4096];
            ///<param name="Dim2D"></param>
            ///<summary>"DD2D Dim2D[3]，分别为最坐端位置，最右端位置，粘贴层起始位置"</summary>
            ///
            //Dim2D = new double[3];
            // Local iconic variables 

            // Local control variables 

            //HTuple hv_WindowHandle = new HTuple();

            HTuple hv_sourcedir = new HTuple();
            HTuple hv_numY = new HTuple();
            HTuple hv_Index = new HTuple(), hv_defectInfo = new HTuple();
            
            HTuple hv_defectInds = new HTuple();
            HTuple hv_Dim2D = new HTuple();
            defectinfosGet = new List<Defect2Dinfo>();
            // Initialize local and output iconic variables 

            try
            {

                
                hv_sourcedir.Dispose();
                //hv_sourcedir = "E:/data/deliver/DD/DD123";
                hv_sourcedir = imagsPath;
                hv_numY = numY;               
                //subdir names
              
                hv_Dim2D.Dispose();
                DD2DdetectX(windowHandle, hv_numY, hv_sourcedir , out List<Defect2Dinfo> defectinfo, out bool ifOk);
                defectinfosGet.AddRange(defectinfo);
                
                //Dim2D[0] = hv_Dim2D[0];
                //Dim2D[1] = hv_Dim2D[1];

            }
            catch (HalconException HDevExpDefaultException)
            {
                hv_sourcedir.Dispose();
                
                throw HDevExpDefaultException;
            }

            
            hv_sourcedir.Dispose();
            
        }
        public void DoActionAll(HTuple windowHandle, string imagsPathAll,string ImagePath, string[] subdir,out double[] hv_Dim2D)
        {
            //HTuple hv_WindowHandle = new HTuple();
            HTuple hv_sourcedir = new HTuple();
            HTuple hv_subdir = new HTuple();
            HTuple hv_Index = new HTuple(), hv_defectInfo = new HTuple();
            HTuple hv_ifOk = new HTuple();
            HTuple hv_ifOk1 = new HTuple();
            HTuple hv_sub = new HTuple();
            HTuple hv_Dim2Dy = new HTuple();
            hv_Dim2D= new double[2];
            // Initialize local and output iconic variables 
            try
            {
                hv_sourcedir.Dispose();
                hv_sourcedir = imagsPathAll;
                //param
                hv_sub.Dispose();
                hv_sub = subdir;
                bool ifOk1 = false;
                DD2DdetectY(windowHandle, hv_sourcedir, hv_sub, ImagePath, out hv_Dim2D, out ifOk1);
                
            }
            catch (HalconException HDevExpDefaultException)
            {
                hv_sourcedir.Dispose();
                
                throw HDevExpDefaultException;
            }
            hv_sourcedir.Dispose();
            hv_sub.Dispose();
            

        }
        public List<Defect2Dinfo> defectTrans(List<Defect2Dinfo> infos)
        {
            List<Defect2Dinfo> listinfo = new List<Defect2Dinfo>();
            double Xstepmm = imgParams[0];     //62.08   plc 间距
            double imgN = imgParams[1];         //27    pcs/列
            double NbyCir = imgParams[2];       //12
            double imgmmW = imgParams[3];     //65    视野mm
            double imgmmH = imgParams[4];      //43    视野mm
            double InDiam = imgParams[5];    //153  mm
            double zoomfactor = imgParams[6];  //0.0625
            double OutDiam = imgParams[7];   //160.5  mm
            double offmm = imgParams[8];      //2.5mm
            //basler  20Million 5472 px x 3648 pixel
            int CWidth = 5472;
            int CHeight = 3648;
            double Cpixmm = CWidth / imgmmW * 1.0;      //  >1   mm2pix
            double Rpixmm = CHeight / imgmmH * 1.0;     //  >1   mm2pix
            float fmidHight= (float)(InDiam * System.Math.PI / NbyCir * Rpixmm);     // pix
            double Xsteppix = Xstepmm * Cpixmm;

            for (int i = 0; i < infos.Count; i++)
            {
                
                var item = infos[i];
                double xCenter = item.numX * Xstepmm;
                double yCenter_mm = item.numY / NbyCir * OutDiam * System.Math.PI;         // 圆周长等分
                double yCenter_angle = item.numY * 360 / NbyCir;                           //度  not rad
                double yE_ang = 360 / NbyCir;                                              //   计算用
                double yE_radHalf = System.Math.PI / NbyCir;                               //  1/2 计算用
                double yDist = InDiam / 2 * System.Math.Cos(yE_radHalf);                   //y垂距  计算用
                double yOffset_rad = System.Math.Atan((CHeight / 2 - item.fRow) / Rpixmm / yDist);     // rad
                double yOffset_mm = yOffset_rad * OutDiam/2;                                 //弧长增量
                //holeCenter  is  center of base hole
                item.Xmm = (float)(xCenter + item.fCol/ Cpixmm- offmm)-holeCenter[0];
                item.Ymm = (float)(yCenter_mm + yOffset_mm + offmm)-holeCenter[1];                       // Notice  旋转方向
                // Yangle 角度还未考虑 holecenter的补偿
                item.Yangle = (float)(yCenter_angle + (yOffset_rad + offmm / OutDiam/2) *180 / System.Math.PI);
                item.CurrentImgNum= infos[i].CurrentImgNum;
                // 
                //public float fRowDrE;
                //public float fColDrE;
                //public float fRowDrA;
                //public float fColDrA;
                //Horizontal
                item.fRowDrE = (float)(CHeight -item.fRow - (CHeight- fmidHight)/2);        //先 mirror  后crop                
                //item.fColDrE = (float)(CWidth + ((item.numX - 1) * Xsteppix) + item.fCol - (2 * (CWidth - Xsteppix)));
                item.fColDrE = (float)(item.numX * Xsteppix + item.fCol );
                //zoom_image
                item.fRowDrE_Zoom = (float)(item.fRowDrE * zoomfactor);
                item.fColDrE_Zoom = (float)(item.fColDrE * zoomfactor);
                item.fwidth_Zoom= (float)(item.fwidth * zoomfactor);
                item.fheight_Zoom= (float)(item.fheight * zoomfactor);
                // rotate_image   Vertical
                item.fRowDrAll = (float)(item.fColDrE_Zoom);
                item.fColDrAll = (float)(2544-(item.numY * fmidHight * zoomfactor + item.fRowDrE_Zoom));

                // struct .other  copy
                listinfo.Add(item);
            }

            return listinfo;
        }
        public void defectChoose(ref List<Defect2Dinfo> infos, out List<Defect2Dinfo> infosOut)
        {
            infosOut = new List<Defect2Dinfo>();
            for (int i = 0; i < infos.Count; i++)
            {
                var item = infos[i];
                if (item.numY==9 && item.numX<10 && item.numX >6 && item.fCol>1000 &&item.fCol<4500)
                {
                    infosOut.Add(item);
                }
            }
        }
        public void computeBaseHole(string holefiledir/*, out double[] baseCenter*/)
        {
            HObject ho_Img, ho_CirXld;
            HOperatorSet.GenEmptyObj(out ho_Img);
            HOperatorSet.GenEmptyObj(out ho_CirXld);
            HTuple hv_ModelID = new HTuple();
            HTuple hv_Files = new HTuple();
            //baseCenter = new double[2];

            hv_Files.Dispose();
            HOperatorSet.ListFiles(holefiledir, "files", out hv_Files);
            {
                HTuple ExpTmpOutVar_0;
                HOperatorSet.TupleRegexpSelect(hv_Files, ".jpg", out ExpTmpOutVar_0);
                hv_Files.Dispose();
                hv_Files = ExpTmpOutVar_0;
            }
            //string holefiledir = Path.Combine(subdirs[holeindex], "03.jpg");
            int holefileIndex = System.Convert.ToInt32(imgParams[10]) - 1;
            HOperatorSet.ReadImage(out ho_Img, hv_Files.TupleSelect(holefileIndex));
            HOperatorSet.GenCircleContourXld(out ho_CirXld, 0, 0, 453, 0, (new HTuple(360)).TupleRad(), "positive", 1);
            hv_ModelID.Dispose();
            HOperatorSet.CreateShapeModelXld(ho_CirXld, "auto", 0, 0, "auto", "auto", "ignore_local_polarity", 5, out hv_ModelID);
            HTuple hv_Row = new HTuple(), hv_Col = new HTuple(), hv_Angle = new HTuple(), hv_Score = new HTuple();
            hv_Row.Dispose(); hv_Col.Dispose(); hv_Angle.Dispose(); hv_Score.Dispose();
            HOperatorSet.FindShapeModel(ho_Img, hv_ModelID, 0, 0, 0.5, 1, 0.5, "least_squares", 0, 0.9, out hv_Row, out hv_Col, out hv_Angle, out hv_Score);
            double imgmmW = imgParams[3];     //65    视野mm
            double imgmmH = imgParams[4];
            int CWidth = 5472;
            int CHeight = 3648;
            double Cpixmm = CWidth / imgmmW * 1.0;      //  >1   mm2pix
            double Rpixmm = CHeight / imgmmH * 1.0;     //  >1   mm2pix
            if ((int)(new HTuple((new HTuple(hv_Score.TupleLength())).TupleGreater(0))) != 0)
            {
                float row = (float)hv_Row.D;
                float col = (float)hv_Col.D;
                //计算该圆孔距离  first Pic LeftMidian Point
                //****************/***************/***************
                //
                //*-----------------------------------------------
                //                                      *
                //****************/***************/***************

                holeCenter[0] = (float)(col / Cpixmm + holefileIndex * imgParams[0]);  //x
                double yDist = imgParams[5] / 2 * System.Math.Cos(System.Math.PI / imgParams[2]);                   //y垂距  计算用
                double yOffset_rad = System.Math.Atan((CHeight / 2 - row) / Rpixmm / yDist);     // rad              
                holeCenter[1] = (float)(yOffset_rad * imgParams[7] / 2);

            }


        }
        public void LeftEdge(HObject ho_Image, HTuple hv_rows, out HTuple hv_ColLeft)
        {




            // Local iconic variables 

            HObject ho_Rectangle1, ho_ImageReduced2, ho_Region;
            HObject ho_RegionFillUp, ho_ConnectedRegions2, ho_SelectedRegions2;
            HObject ho_RegionOpening, ho_RegionClosing1;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_UsedThreshold = new HTuple(), hv_Height1 = new HTuple();
            HTuple hv_Width1 = new HTuple(), hv_Ratio = new HTuple();
            HTuple hv_Row12 = new HTuple(), hv_Columns = new HTuple();
            HTuple hv_Row22 = new HTuple(), hv_Column21 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing1);
            hv_ColLeft = new HTuple();
            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                ho_Rectangle1.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle1, hv_rows.TupleSelect(0), 0, hv_rows.TupleSelect(
                    1), hv_Width - 1);
                ho_ImageReduced2.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_Rectangle1, out ho_ImageReduced2);
                ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced2, out ho_Region, "max_separability",
                    "light", out hv_UsedThreshold);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_RegionFillUp, out ho_ConnectedRegions2);
                hv_Height1.Dispose(); hv_Width1.Dispose(); hv_Ratio.Dispose();
                HOperatorSet.HeightWidthRatio(ho_ConnectedRegions2, out hv_Height1, out hv_Width1,
                    out hv_Ratio);
                ho_SelectedRegions2.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions2, out ho_SelectedRegions2, "height",
                    "and", (((hv_rows.TupleSelect(1)) - (hv_rows.TupleSelect(0))) / 3) * 2, ((hv_rows.TupleSelect(
                    1)) - (hv_rows.TupleSelect(0))) + 10);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_SelectedRegions2, out ho_RegionOpening, 11,
                    11);
                ho_RegionClosing1.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening, out ho_RegionClosing1, 11,
                    11);
                hv_Row12.Dispose(); hv_Columns.Dispose(); hv_Row22.Dispose(); hv_Column21.Dispose();
                HOperatorSet.SmallestRectangle1(ho_RegionClosing1, out hv_Row12, out hv_Columns,
                    out hv_Row22, out hv_Column21);
                hv_ColLeft.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ColLeft = hv_Columns.TupleMin()
                        ;
                }
                ho_Rectangle1.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_RegionOpening.Dispose();
                ho_RegionClosing1.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_UsedThreshold.Dispose();
                hv_Height1.Dispose();
                hv_Width1.Dispose();
                hv_Ratio.Dispose();
                hv_Row12.Dispose();
                hv_Columns.Dispose();
                hv_Row22.Dispose();
                hv_Column21.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle1.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_RegionOpening.Dispose();
                ho_RegionClosing1.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_UsedThreshold.Dispose();
                hv_Height1.Dispose();
                hv_Width1.Dispose();
                hv_Ratio.Dispose();
                hv_Row12.Dispose();
                hv_Columns.Dispose();
                hv_Row22.Dispose();
                hv_Column21.Dispose();

                //throw HDevExpDefaultException;
            }
        }
        public void RightEdge(HObject ho_ImageR, HTuple hv_rows, out HTuple hv_RightCol)
        {




            // Local iconic variables 

            HObject ho_Rectangle, ho_ImageReduced1, ho_Region3;
            HObject ho_RegionClosing, ho_ConnectedRegions1, ho_SelectedRegions1;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_UsedThreshold3 = new HTuple(), hv_Row11 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row21 = new HTuple();
            HTuple hv_Colrights = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_Region3);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            hv_RightCol = new HTuple();
            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_ImageR, out hv_Width, out hv_Height);
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle, hv_rows.TupleSelect(0), 0, hv_rows.TupleSelect(
                    1), hv_Width - 1);
                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageR, ho_Rectangle, out ho_ImageReduced1);
                ho_Region3.Dispose(); hv_UsedThreshold3.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced1, out ho_Region3, "max_separability",
                    "light", out hv_UsedThreshold3);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_Region3, out ho_RegionClosing, 11, hv_Height / 4);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions1);
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, "height",
                    "and", (((hv_rows.TupleSelect(1)) - (hv_rows.TupleSelect(0))) / 3) * 2, ((hv_rows.TupleSelect(
                    1)) - (hv_rows.TupleSelect(0))) + 10);
                hv_Row11.Dispose(); hv_Column1.Dispose(); hv_Row21.Dispose(); hv_Colrights.Dispose();
                HOperatorSet.SmallestRectangle1(ho_SelectedRegions1, out hv_Row11, out hv_Column1,
                    out hv_Row21, out hv_Colrights);
                hv_RightCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RightCol = hv_Colrights.TupleMax()
                        ;
                }
                ho_Rectangle.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region3.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_UsedThreshold3.Dispose();
                hv_Row11.Dispose();
                hv_Column1.Dispose();
                hv_Row21.Dispose();
                hv_Colrights.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region3.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_UsedThreshold3.Dispose();
                hv_Row11.Dispose();
                hv_Column1.Dispose();
                hv_Row21.Dispose();
                hv_Colrights.Dispose();

                //throw HDevExpDefaultException;
            }
        }
    }
}




