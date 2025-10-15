using System.Runtime.InteropServices;

namespace TianWeiToolsPro.Motion.Api.DMC;

/// <summary>雷赛DMC2410运动控制卡Api </summary>
public class Dmc2410Api
{

    private const string DllName = "Dmc2410.dll";


    //---------------------   板卡初始和配置函数  ----------------------
    /********************************************************************************
    ** 函数名称: d2410_board_init
    ** 功能描述: 控制板初始化，设置初始化和速度等设置
    ** 输　  入: 无
    ** 返 回 值: 0：无卡； 1-8：成功(实际卡数) 
    **           1001 + j: j号卡初始化出错 从1001开始。
    ** 修    改:  
    ** 修改日期: 
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_board_init", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern ushort d2410_board_init();

    /********************************************************************************
    ** 函数名称: d2410_board_close
    ** 功能描述: 关闭所有卡
    ** 输　  入: 无
    ** 返 回 值: 无
    ** 日    期: 
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_board_close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_board_close();

    /********************************************************************************
    ** 函数名称: 控制卡复位
    ** 功能描述: 复位所有卡，只能在初始化完成之后调用．
    ** 输　  入: 无
    ** 返 回 值: 无
    ** 日    期: 
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_board_rest", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_board_rest();




    //脉冲输入输出配置
    /********************************************************************************
    ** 函数名称: d2410_set_pulse_outmode
    ** 功能描述: 脉冲输出方式的设置
    ** 输　  入: axis - (0 - 3), outmode: 0 - 7
    **           6:正交脉冲，A相超前; 7:正交脉冲，B相超前
    ** 返 回 值: 无 
    ** 修改日期：2007.1.27
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_set_pulse_outmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_pulse_outmode(ushort axis, ushort outmode);

    //专用信号设置函数
    [DllImport(DllName, EntryPoint = "d2410_config_SD_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_SD_PIN(ushort axis, ushort enable, ushort sd_logic, ushort sd_mode);
    [DllImport(DllName, EntryPoint = "d2410_config_PCS_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_PCS_PIN(ushort axis, ushort enable, ushort pcs_logic);
    [DllImport(DllName, EntryPoint = "d2410_config_INP_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_INP_PIN(ushort axis, ushort enable, ushort inp_logic);
    [DllImport(DllName, EntryPoint = "d2410_config_ERC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_ERC_PIN(ushort axis, ushort enable, ushort erc_logic, ushort erc_width, ushort erc_off_time);

    [DllImport(DllName, EntryPoint = "d2410_config_ALM_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_ALM_PIN(ushort axis, ushort alm_logic, ushort alm_action);
    [DllImport(DllName, EntryPoint = "d2410_config_EL_MODE", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_EL_MODE(ushort axis, ushort el_mode);
    [DllImport(DllName, EntryPoint = "d2410_set_HOME_pin_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_HOME_pin_logic(ushort axis, ushort org_logic, ushort filter);

    [DllImport(DllName, EntryPoint = "d2410_write_SEVON_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_write_SEVON_PIN(ushort axis, ushort on_off);
    [DllImport(DllName, EntryPoint = "d2410_read_SEVON_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_SEVON_PIN(ushort axis);

    [DllImport(DllName, EntryPoint = "d2410_write_ERC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_write_ERC_PIN(ushort axis, ushort sel);
    [DllImport(DllName, EntryPoint = "d2410_read_RDY_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_RDY_PIN(ushort axis);

    //通用输入/输出控制函数
    [DllImport(DllName, EntryPoint = "d2410_read_inbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_inbit(ushort cardno, ushort bitno);
    [DllImport(DllName, EntryPoint = "d2410_write_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_write_outbit(ushort cardno, ushort bitno, ushort on_off);
    [DllImport(DllName, EntryPoint = "d2410_read_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_outbit(ushort cardno, ushort bitno);

    [DllImport(DllName, EntryPoint = "d2410_read_inport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_inport(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2410_read_outport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_outport(ushort cardno);
    [DllImport(DllName, EntryPoint = "d2410_write_outport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_write_outport(ushort cardno, uint port_value);

    //制动函数
    [DllImport(DllName, EntryPoint = "d2410_decel_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_decel_stop(ushort axis, double Tdec);
    [DllImport(DllName, EntryPoint = "d2410_imd_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_imd_stop(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_emg_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_emg_stop();
    [DllImport(DllName, EntryPoint = "d2410_simultaneous_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_simultaneous_stop(ushort axis);

    //位置设置和读取函数
    [DllImport(DllName, EntryPoint = "d2410_get_position", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_get_position(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_set_position", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_position(ushort axis, int current_position);

    //状态检测函数
    [DllImport(DllName, EntryPoint = "d2410_check_done", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern ushort d2410_check_done(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_prebuff_status", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern ushort d2410_prebuff_status(ushort axis);

    [DllImport(DllName, EntryPoint = "d2410_axis_io_status", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern ushort d2410_axis_io_status(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_axis_status", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern ushort d2410_axis_status(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_get_rsts", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2410_get_rsts(ushort axis);

    //速度设置
    [DllImport(DllName, EntryPoint = "d2410_variety_speed_range", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_variety_speed_range(ushort axis, ushort chg_enable, double Max_Vel);
    [DllImport(DllName, EntryPoint = "d2410_read_current_speed", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern double d2410_read_current_speed(ushort axis);

    [DllImport(DllName, EntryPoint = "d2410_change_speed", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_change_speed(ushort axis, double Curr_Vel);
    [DllImport(DllName, EntryPoint = "d2410_set_vector_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_vector_profile(double Min_Vel, double Max_Vel, double Tacc, double Tdec);
    [DllImport(DllName, EntryPoint = "d2410_set_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_profile(ushort axis, double Min_Vel, double Max_Vel, double Tacc, double Tdec);
    [DllImport(DllName, EntryPoint = "d2410_set_s_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_s_profile(ushort axis, double Min_Vel, double Max_Vel, double Tacc, double Tdec, int Sacc, int Sdec);
    [DllImport(DllName, EntryPoint = "d2410_set_st_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_st_profile(ushort axis, double Min_Vel, double Max_Vel, double Tacc, double Tdec, double Tsacc, double Tsdec);
    [DllImport(DllName, EntryPoint = "d2410_reset_target_position", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_reset_target_position(ushort axis, int dist);

    //单轴定长运动
    [DllImport(DllName, EntryPoint = "d2410_t_pmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_t_pmove(ushort axis, int Dist, ushort posi_mode);
    [DllImport(DllName, EntryPoint = "d2410_ex_t_pmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_ex_t_pmove(ushort axis, int Dist, ushort posi_mode);


    [DllImport(DllName, EntryPoint = "d2410_s_pmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_s_pmove(ushort axis, int Dist, ushort posi_mode);
    [DllImport(DllName, EntryPoint = "d2410_ex_s_pmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_ex_s_pmove(ushort axis, int Dist, ushort posi_mode);

    //单轴连续运动
    [DllImport(DllName, EntryPoint = "d2410_s_vmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_s_vmove(ushort axis, ushort dir);
    [DllImport(DllName, EntryPoint = "d2410_t_vmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_t_vmove(ushort axis, ushort dir);

    //线性插补
    [DllImport(DllName, EntryPoint = "d2410_t_line2", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_t_line2(ushort axis1, int Dist1, ushort axis2, int Dist2, ushort posi_mode);
    [DllImport(DllName, EntryPoint = "d2410_t_line3", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_t_line3(ref ushort axis, int Dist1, int Dist2, int Dist3, ushort posi_mode);
    [DllImport(DllName, EntryPoint = "d2410_t_line4", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_t_line4(ushort cardno, int Dist1, int Dist2, int Dist3, int Dist4, ushort posi_mode);


    //手轮运动
    [DllImport(DllName, EntryPoint = "d2410_set_handwheel_inmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_handwheel_inmode(ushort axis, ushort inmode, ushort count_dir);
    [DllImport(DllName, EntryPoint = "d2410_handwheel_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_handwheel_move(ushort axis, double vh);

    //找原点
    [DllImport(DllName, EntryPoint = "d2410_config_home_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_home_mode(ushort axis, ushort mode, ushort EZ_count);
    [DllImport(DllName, EntryPoint = "d2410_home_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_home_move(ushort axis, ushort home_mode, ushort vel_mode);

    //圆弧插补
    [DllImport(DllName, EntryPoint = "d2410_arc_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_arc_move(ref ushort axis, ref int target_pos, ref int cen_pos, ushort arc_dir);
    [DllImport(DllName, EntryPoint = "d2410_rel_arc_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_rel_arc_move(ref ushort axis, ref int rel_pos, ref int rel_cen, ushort arc_dir);

    //脉冲当量设置和椭圆插补, 脉冲闭环
    [DllImport(DllName, EntryPoint = "d2410_get_equiv", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_get_equiv(ushort axis, ref double equiv);
    [DllImport(DllName, EntryPoint = "d2410_set_equiv", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_set_equiv(ushort axis, double new_equiv);
    [DllImport(DllName, EntryPoint = "d2410_get_position_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_get_position_unitmm(ushort axis, ref double pos_by_mm);
    [DllImport(DllName, EntryPoint = "d2410_set_position_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_set_position_unitmm(ushort axis, double pos_by_mm);
    [DllImport(DllName, EntryPoint = "d2410_read_current_speed_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_current_speed_unitmm(ushort axis, ref double current_speed);
    [DllImport(DllName, EntryPoint = "d2410_get_encoder_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_get_encoder_unitmm(ushort axis, ref double encoder_pos_by_mm);
    [DllImport(DllName, EntryPoint = "d2410_set_encoder_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_set_encoder_unitmm(ushort axis, double encoder_pos_by_mm);
    [DllImport(DllName, EntryPoint = "d2410_arc_move_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_arc_move_unitmm(ref ushort axis, ref double target_pos, ref double cen_pos, ushort arc_dir);
    [DllImport(DllName, EntryPoint = "d2410_rel_arc_move_unitmm", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_rel_arc_move_unitmm(ref ushort axis, ref double rel_pos, ref double rel_cen, ushort arc_dir);

    //设置和读取位置比较信号
    [DllImport(DllName, EntryPoint = "d2410_config_CMP_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_CMP_PIN(ushort axis, ushort cmp1_enable, ushort cmp2_enable, ushort CMP_logic);
    [DllImport(DllName, EntryPoint = "d2410_read_CMP_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_read_CMP_PIN(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_write_CMP_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_write_CMP_PIN(ushort axis, ushort on_off);
    [DllImport(DllName, EntryPoint = "d2410_config_comparator", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_comparator(ushort axis, ushort cmp1_condition, ushort cmp2_condition, ushort source_sel, ushort SL_action);
    [DllImport(DllName, EntryPoint = "d2410_set_comparator_data", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_comparator_data(ushort axis, uint cmp1_data, uint cmp2_data);



    //---------------------   编码器计数功能PLD  ----------------------//
    [DllImport(DllName, EntryPoint = "d2410_get_encoder", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2410_get_encoder(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_set_encoder", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_encoder(ushort axis, uint encoder_value);
    [DllImport(DllName, EntryPoint = "d2410_config_EZ_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_EZ_PIN(ushort axis, ushort ez_logic, ushort ez_mode);
    [DllImport(DllName, EntryPoint = "d2410_config_LTC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_LTC_PIN(ushort axis, ushort ltc_logic, ushort ltc_mode);
    [DllImport(DllName, EntryPoint = "d2410_config_latch_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_latch_mode(ushort cardno, ushort all_enable);
    [DllImport(DllName, EntryPoint = "d2410_counter_config", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_counter_config(ushort axis, ushort mode);
    [DllImport(DllName, EntryPoint = "d2410_get_latch_value", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2410_get_latch_value(ushort axis);
    [DllImport(DllName, EntryPoint = "d2410_get_latch_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2410_get_latch_flag(ushort cardno);
    [DllImport(DllName, EntryPoint = "d2410_reset_latch_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_reset_latch_flag(ushort cardno);
    [DllImport(DllName, EntryPoint = "d2410_get_counter_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2410_get_counter_flag(ushort cardno);
    [DllImport(DllName, EntryPoint = "d2410_reset_counter_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_reset_counter_flag(ushort cardno);
    [DllImport(DllName, EntryPoint = "d2410_reset_clear_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_reset_clear_flag(ushort cardno);
    [DllImport(DllName, EntryPoint = "d2410_triger_chunnel", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_triger_chunnel(ushort cardno, ushort num);
    [DllImport(DllName, EntryPoint = "d2410_set_speaker_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_set_speaker_logic(ushort cardno, ushort logic);

    //other
    [DllImport(DllName, EntryPoint = "d2410_config_EMG_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2410_config_EMG_PIN(ushort cardno, ushort enable, ushort emg_logic);


    //增加同时起停操作
    /********************************************************************************
    ** 函数名称: d2410_set_t_move_all
    ** 功能描述: 多轴同步运动设定
    ** 输　  入: TotalAxes: 轴数,  pAxis:轴列表, pDist:位移列表
                 posi_mode: 0-相对, 1-绝对
    ** 返 回 值: 1:正确 , -1:参数错
    ** 
    ** 全局变量: 无
    ** 修改内容: 
    ** 修改日期:   
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_set_t_move_all", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_set_t_move_all(ushort TotalAxes, ref ushort pAxis, ref uint pDist, ushort posi_mode);

    /********************************************************************************
    ** 函数名称: d2410_start_move_all
    ** 功能描述: 多轴同步运动
    ** 输　  入: TotalAxes: 第一轴轴号
    ** 返 回 值: 1:正确 , -1:参数错
    ** 
    ** 全局变量: 无
    ** 修改内容: 
    ** 修改日期:      
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_start_move_all", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_start_move_all(ushort FirstAxis);

    /********************************************************************************
    ** 函数名称: d2410_set_sync_option
    ** 功能描述: 多轴同步选项设定, 注意: 使用后必须关闭此功能, 将sync_option1清0.
    ** 输　  入: axis:轴号
                 sync_stop_on: 1:当CSTOP 信号来时,轴停止; 
                 cstop_output_on: 当异常停止时输出 CSTOP信号
                 sync_option1: 0:立即启动, 1: 等待CSTA信号 或是启动命令 
                 sync_option2: 无用
    ** 返 回 值: 1:正确 , -1:参数错
    ** 
    ** 全局变量: 无
    ** 修改内容: 
    ** 修改日期:     
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_set_sync_option", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_set_sync_option(ushort axis, ushort sync_stop_on, ushort cstop_output_on, ushort sync_option1, ushort sync_option2);

    /********************************************************************************
    ** 函数名称: d2410_set_sync_stop_mode
    ** 功能描述: 设置同步停止的减速方式
    ** 输　  入: axis: 轴号
                 stop_mode:  0- 立即停止, 1-减速停止
    ** 返 回 值: 1:正确 , -1:参数错
    ** 
    ** 全局变量: 无
    ** 修改内容: 
    ** 修改日期:      
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_set_sync_stop_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_set_sync_stop_mode(ushort axis, ushort stop_mode);

    /********************************************************************************
    ** 函数名称: d2410_config_CSTA_PIN
    ** 功能描述: 设置同步启动信号, 只能为低有效, 配置为电平或是边沿信号触发,默认为电平触发
    ** 输　  入: axis: 轴号
                 edge_mode:  0- 电平, 1-边沿
    ** 返 回 值: 1
    ** 
    ** 全局变量: 无
    ** 修改内容: 
    ** 修改日期: 
    *********************************************************************************/
    [DllImport(DllName, EntryPoint = "d2410_config_CSTA_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_config_CSTA_PIN(ushort axis, ushort edge_mode);


    //脉冲闭环操作
    [DllImport(DllName, EntryPoint = "d2410_pulse_loop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2410_pulse_loop(ushort axis);
}
