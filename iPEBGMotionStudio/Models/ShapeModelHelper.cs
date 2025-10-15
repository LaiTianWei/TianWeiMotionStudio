public class ShapeModel
{
    /*************************************************
    Function:       //	CreateScaledShapeModel
    Description:    //	创建模版集

    Input:          //	Template:模版图片的边缘图
                    //	PyrLevel:金字塔缩小层数
                    //	AngleStart,AngleExtent,AngleStep:旋转角度候选参数
                    //	ScaleMin,ScaleMax,ScaleStep:缩放比例候选参数

    Output:         //	pModelImageSet,pModelPointSet,pScaleSet,pAngleSet:模版集指针
    Return:         //  无
    Others:         //	
    *************************************************/
    public void CreateScaledShapeModel(Mat templateImage, int pyrLevel, int angleStart, int angleExtent, int angleStep, float scaleMin, float scaleMax, float scaleStep,
        out List<Mat> modelImageSet, out List<int> modelPointSet, out List<float> scaleSet, out List<float> angleSet)
    {
        modelImageSet = [];
        modelPointSet = [];
        angleSet = [];
        scaleSet = [];

        while (scaleMin <= scaleMax)
        {
            scaleSet.Add(scaleMax);
            scaleMax -= scaleStep;
        }

        while (angleStart <= angleExtent)
        {
            angleSet.Add(angleExtent);
            angleExtent -= angleStep;
        }

        // 模版生成	
        for (int level = 0; level <= pyrLevel; level++)
        {
            Mat pyrModelImage = templateImage.Clone();
            for (int i = 0; i < level; i++)
            {
                Cv2.PyrDown(pyrModelImage, pyrModelImage);
            }

            // 缩放
            foreach (var scale in scaleSet)
            {
                Mat scaleImage = new();
                Cv2.Resize(pyrModelImage, scaleImage, new((int)(pyrModelImage.Width * scale), (int)(pyrModelImage.Height * scale)), 0, 0, InterpolationFlags.Linear);

                // 旋转
                foreach (var angle in angleSet)
                {
                    Mat rotateImage = new();
                    ImRotate(scaleImage, rotateImage, angle);

                    Cv2.Canny(rotateImage, rotateImage, 50, 100, 3, false);
                    rotateImage /= 255;

                    modelImageSet.Add(rotateImage);

                    int pointNum = 0;
                    for (int i = 0; i < rotateImage.Width; i++)
                    {
                        for (int j = 0; j < rotateImage.Height; j++)
                        {
                            if (rotateImage.Get<Vec3b>(j, i)[0] != 0)
                                pointNum++;
                        }
                    }
                    modelPointSet.Add(pointNum);
                }
            }
        }
    }



    /*************************************************
    Function:       //	FindScaledShapeModel
    Description:    //	在一张图片中搜索与模版相似的图形

    Input:          //	Image:待检测图片
                    //	ModelImageSet，ModelPointSet，ScaleSet，AngleSet:模版集
                    //	PyrLevel:金字塔缩小层数
                    //	MinScore:筛选相似度阈值		
    Output:         //	pRow,pCol,pScale,pAngle,pScore:输出匹配到的元素参数集合的指针
    Return:         //  无
    Others:         //	使用该函数前需要先调用CreateScaledShapeModel
    *************************************************/
    public void FindScaledShapeModel(Mat image, List<Mat> modelImageSet, List<int> modelPointSet, List<float> scaleSet, List<float> angleSet, int pyrLevel, float minScore,
        out List<int> row, out List<int> col, out List<double> scales, out List<double> angles, out List<double> scores)
    {
        row = [];
        col = [];
        scales = [];
        angles = [];
        scores = [];

        bool findFlag = false;

        // 金字塔分层匹配
        for (int level = pyrLevel; !findFlag && level >= pyrLevel; level--)
        {
            Mat pyrSrcImage = image.Clone();
            for (int i = 0; i < level; i++)
            {
                Cv2.PyrDown(pyrSrcImage, pyrSrcImage);
            }

            int kernSize = (int)Math.Floor(Math.Sqrt(Math.Min(pyrSrcImage.Rows / 100, pyrSrcImage.Cols / 100)));
            Mat kern = new(2 * kernSize + 1, 2 * kernSize + 1, MatType.CV_8U, new Scalar(1));

            Mat blurImage = new();
            Cv2.Filter2D(pyrSrcImage, blurImage, pyrSrcImage.Type(), kern);

            Mat tempBlurImage = new();
            blurImage.ConvertTo(tempBlurImage, MatType.CV_8U);
            tempBlurImage /= 255;
            int parallelNum = scaleSet.Count * angleSet.Count;

            // Parallel processing can be added here if needed
            for (int k = 0; k < parallelNum; k++)
            {
                Mat scoreImage = new(tempBlurImage.Size(), MatType.CV_16U);
                Mat tempModelImage = modelImageSet[modelImageSet.Count - 1 - k];
                int tempPointNum = modelPointSet[modelPointSet.Count - 1 - k];
                Cv2.Filter2D(tempBlurImage, scoreImage, scoreImage.Type(), tempModelImage);

                while (true)
                {
                    int[] idx_min = [255, 255], idx_max = { 255, 255 };
                    Cv2.MinMaxIdx(scoreImage, out double v_min, out double v_max, idx_min, idx_max);
                    scoreImage.Set<ushort>(idx_max[0], idx_max[1], 0);

                    double maxScore = v_max / tempPointNum;
                    if (maxScore > minScore)
                    {
                        float scale = scaleSet[scaleSet.Count - 1 - (k) / angleSet.Count];
                        float angle = angleSet[angleSet.Count - 1 - (k) % angleSet.Count];
                        row.Add(idx_max[1] * (int)Math.Pow(2, level));
                        col.Add(idx_max[0] * (int)Math.Pow(2, level));
                        scales.Add(scale);
                        angles.Add(angle);
                        scores.Add(maxScore);
                    }
                    else break;
                }
            }
        }
    }

    public void ImRotate(Mat srcImg, Mat dstImg, double angle)
    {
        int heightNew = (int)(srcImg.Width * Math.Abs(Math.Sin(angle * Math.PI / 180)) + srcImg.Height * Math.Abs(Math.Cos(angle * Math.PI / 180)));
        int widthNew = (int)(srcImg.Height * Math.Abs(Math.Sin(angle * Math.PI / 180)) + srcImg.Width * Math.Abs(Math.Cos(angle * Math.PI / 180)));
        int len = Math.Max(srcImg.Width, srcImg.Height);
        Point2f pt = new(len / 2f, len / 2f);
        Mat r = Cv2.GetRotationMatrix2D(pt, angle, 1.0);
        r.Set(0, 2, r.At<double>(0, 2) + (widthNew - srcImg.Width) / 2);
        r.Set(1, 2, r.At<double>(1, 2) + (heightNew - srcImg.Height) / 2);
        Cv2.WarpAffine(srcImg, dstImg, r, new(widthNew, heightNew), InterpolationFlags.Linear, BorderTypes.Replicate);
    }
}
