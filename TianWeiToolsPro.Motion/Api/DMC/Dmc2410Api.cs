using System.Runtime.InteropServices;

namespace TianWeiToolsPro.Motion.Api.DMC;

/// <summary>雷赛DMC2C80运动控制卡Api </summary>
public class Dmc2C80Api
{

    private const string DllName = "dmc2c80.dll";



    [DllImport(DllName, EntryPoint = "d2c80_board_init", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_board_init();

    [DllImport(DllName, EntryPoint = "d2c80_board_close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void d2c80_board_close();

    [DllImport(DllName, EntryPoint = "d2c80_board_reset", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_board_reset(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_get_card_version", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_card_version(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_get_card_soft_version", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_card_soft_version(ushort card, ref ushort firm_id, ref uint sub_firm_id);

    [DllImport(DllName, EntryPoint = "d2c80_get_client_ID", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_client_ID(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_get_lib_version", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_lib_version();

    [DllImport(DllName, EntryPoint = "d2c80_get_card_ID", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_card_ID(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_get_total_axes", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_total_axes(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_test_software", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_test_software(ushort card, ushort testid, ushort para1, ushort para2, ushort para3);

    [DllImport(DllName, EntryPoint = "d2c80_test_hardware", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_test_hardware(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_download_firmware", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_download_firmware(ushort card, string pfilename);

    //脉冲输入输出配置
    [DllImport(DllName, EntryPoint = "d2c80_set_pulse_outmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_pulse_outmode(ushort axis, ushort outmode);


    [DllImport(DllName, EntryPoint = "d2c80_counter_config", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_counter_config(ushort axis, ushort mode);

    //添加配置读
    [DllImport(DllName, EntryPoint = "d2c80_get_pulse_outmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_pulse_outmode(ushort axis, ref ushort outmode);

    [DllImport(DllName, EntryPoint = "d2c80_get_counter_config", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_counter_config(ushort axis, ref ushort mode);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_INP_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_INP_PIN(ushort axis, ref ushort enable, ref ushort inp_logic);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_ERC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_ERC_PIN(ushort axis, ref ushort enable, ref ushort erc_logic, ref ushort erc_width, ref ushort erc_off_time);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_EMG_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_EMG_PIN(ushort cardno, ref ushort enbale, ref ushort emg_logic);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_ALM_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_ALM_PIN(ushort axis, ref ushort enable, ref ushort alm_logic, ref ushort alm_action);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_EL_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_EL_PIN(ushort axis, ref ushort el_logic, ref ushort el_mode);//el_mode 限位开关 ZhangKF

    [DllImport(DllName, EntryPoint = "d2c80_get_config_HOME_PIN_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_HOME_PIN_logic(ushort axis, ref ushort org_logic, ref ushort filter);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_home_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_home_mode(ushort axis, ref ushort home_dir, ref double vel, ref ushort home_mode, ref ushort EZ_count);

    [DllImport(DllName, EntryPoint = "d2c80_get_handwheel_inmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_handwheel_inmode(ushort axis, ref ushort inmode, ref double multi);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_LTC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_LTC_PIN(ushort axis, ref ushort ltc_logic, ref ushort ltc_mode);

    //专用信号设置函数
    [DllImport(DllName, EntryPoint = "d2c80_config_INP_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_INP_PIN(ushort axis, ushort enable, ushort inp_logic);

    [DllImport(DllName, EntryPoint = "d2c80_config_ERC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_ERC_PIN(ushort axis, ushort enable, ushort erc_logic, ushort erc_width, ushort erc_off_time);

    [DllImport(DllName, EntryPoint = "d2c80_config_EMG_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_EMG_PIN(ushort cardno, ushort option, ushort emg_logic);

    [DllImport(DllName, EntryPoint = "d2c80_config_ALM_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_ALM_PIN(ushort axis, ushort enbale, ushort alm_logic, ushort alm_action);

    //new
    [DllImport(DllName, EntryPoint = "d2c80_config_EL_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_EL_PIN(ushort axis, ushort el_logic, ushort el_mode);//el_mode 限位开关 ZhangKF

    [DllImport(DllName, EntryPoint = "d2c80_config_HOME_PIN_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_HOME_PIN_logic(ushort axis, ushort org_logic, ushort filter);

    [DllImport(DllName, EntryPoint = "d2c80_write_ERC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_write_ERC_PIN(ushort axis, ushort sel);

    [DllImport(DllName, EntryPoint = "d2c80_set_backlash", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_backlash(ushort axis, int backlash);

    [DllImport(DllName, EntryPoint = "d2c80_get_backlash", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_backlash(ushort axis, ref int backlash);

    //通用输入/输出控制函数
    [DllImport(DllName, EntryPoint = "d2c80_read_inbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_read_inbit(ushort cardno, ushort bitno);

    [DllImport(DllName, EntryPoint = "d2c80_write_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_write_outbit(ushort cardno, ushort bitno, ushort on_off);

    [DllImport(DllName, EntryPoint = "d2c80_read_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_read_outbit(ushort cardno, ushort bitno);

    [DllImport(DllName, EntryPoint = "d2c80_read_inport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_read_inport(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_read_outport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_read_outport(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_write_outport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_write_outport(ushort cardno, uint port_value);

    //制动函数
    [DllImport(DllName, EntryPoint = "d2c80_decel_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_decel_stop(ushort axis, double dec);

    [DllImport(DllName, EntryPoint = "d2c80_imd_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_imd_stop(ushort axis);

    [DllImport(DllName, EntryPoint = "d2c80_emg_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_emg_stop();//急停 ZhangKF 

    [DllImport(DllName, EntryPoint = "d2c80_simultaneous_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_simultaneous_stop(ushort axis);

    //位置设置和读取函数
    [DllImport(DllName, EntryPoint = "d2c80_get_position", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_get_position(ushort axis);

    [DllImport(DllName, EntryPoint = "d2c80_set_position", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_position(ushort axis, int current_position);

    //状态检测函数
    [DllImport(DllName, EntryPoint = "d2c80_check_done", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_check_done(ushort axis);

    [DllImport(DllName, EntryPoint = "d2c80_axis_io_status", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_axis_io_status(ushort axis);

    //速度设置
    [DllImport(DllName, EntryPoint = "d2c80_read_current_speed", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern double d2c80_read_current_speed(ushort axis);

    [DllImport(DllName, EntryPoint = "d2c80_read_vector_speed", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern double d2c80_read_vector_speed(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_change_speed", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_change_speed(ushort axis, double Curr_Vel);

    [DllImport(DllName, EntryPoint = "d2c80_set_vector_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_vector_profile(ushort cardno, double s_para, double Max_Vel, double acc, double dec);

    [DllImport(DllName, EntryPoint = "d2c80_get_vector_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_vector_profile(ushort cardno, ref double s_para, ref double Max_Vel, ref double acc, ref double dec);

    [DllImport(DllName, EntryPoint = "d2c80_set_vector_profile_MultiCoor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_vector_profile_MultiCoor(ushort cardno, double s_para, double Max_Vel, double acc, double dec, ushort iCoor);

    [DllImport(DllName, EntryPoint = "d2c80_get_vector_profile_MultiCoor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_vector_profile_MultiCoor(ushort cardno, ref double s_para, ref double Max_Vel, ref double acc, ref double dec, ushort iCoor);

    ///<summary>设置单轴运动速度</summary>
    ///<param name="axis">轴号</param>
    ///<param name="option">最小速度</param>
    ///<param name="Max_Vel">最大速度</param>
    ///<param name="acc">加速时间</param>
    ///<param name="dec">减速时间</param>
    [DllImport(DllName, EntryPoint = "d2c80_set_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_profile(ushort axis, double option, double Max_Vel, double acc, double dec);


    [DllImport(DllName, EntryPoint = "d2c80_set_s_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_s_profile(ushort axis, double s_para);

    [DllImport(DllName, EntryPoint = "d2c80_get_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_profile(ushort axis, ref double option, ref double Max_Vel, ref double acc, ref double dec);
    [DllImport(DllName, EntryPoint = "d2c80_get_s_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_s_profile(ushort axis, ref double s_para);

    [DllImport(DllName, EntryPoint = "d2c80_reset_target_position", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_reset_target_position(ushort axis, int dist);

    //单轴定长运动
    [DllImport(DllName, EntryPoint = "d2c80_pmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_pmove(ushort axis, int Dist, ushort posi_mode);

    ///<summary>单轴连续运动</summary>
    [DllImport(DllName, EntryPoint = "d2c80_vmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_vmove(ushort axis, ushort dir, double vel);

    //线性插补
    [DllImport(DllName, EntryPoint = "d2c80_line2", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_line2(ushort axis1, int Dist1, ushort axis2, int Dist2, ushort posi_mode);

    [DllImport(DllName, EntryPoint = "d2c80_line3", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_line3(ushort[] axis, int Dist1, int Dist2, int Dist3, ushort posi_mode);

    [DllImport(DllName, EntryPoint = "d2c80_line4", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_line4(ushort cardno, int Dist1, int Dist2, int Dist3, int Dist4, ushort posi_mode);

    [DllImport(DllName, EntryPoint = "d2c80_lineN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_lineN(ushort axisNum, ushort[] piaxisList, int[] pPosList, ushort posi_mode);

    ///<summary>直线插补运动</summary>
    ///<param name="axis1">X轴号</param>
    ///<param name="Dist1">X轴位置</param>
    ///<param name="axis2">Y轴号</param>
    ///<param name="Dist2">Y轴位置</param>
    ///<param name="posi_mode">坐标模式 0 - 相对坐标  1 - 绝对坐标</param>
    [DllImport(DllName, EntryPoint = "d2c80_line2_MultiCoor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_line2_MultiCoor(ushort axis1, int Dist1, ushort axis2, int Dist2, ushort posi_mode, ushort iCoor);

    //手轮运动
    [DllImport(DllName, EntryPoint = "d2c80_set_handwheel_inmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_handwheel_inmode(ushort axis, ushort inmode, double multi);

    [DllImport(DllName, EntryPoint = "d2c80_handwheel_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_handwheel_move(ushort axis);

    //找原点
    [DllImport(DllName, EntryPoint = "d2c80_config_home_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_home_mode(ushort axis, ushort home_dir, double vel, ushort home_mode, ushort EZ_count);

    [DllImport(DllName, EntryPoint = "d2c80_home_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_home_move(ushort axis);

    //圆弧插补
    [DllImport(DllName, EntryPoint = "d2c80_arc_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_arc_move(ushort[] axis, int[] target_pos, int[] cen_pos, ushort arc_dir);

    [DllImport(DllName, EntryPoint = "d2c80_rel_arc_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_rel_arc_move(ushort[] axis, int[] rel_pos, int[] rel_cen, ushort arc_dir);


    //设置和读取位置比较信号
    [DllImport(DllName, EntryPoint = "d2c80_compare_config", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_compare_config(ushort card, ushort enable, ushort axis, ushort cmp_source);

    [DllImport(DllName, EntryPoint = "d2c80_compare_get_config", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_compare_get_config(ushort card, ref ushort enable, ref ushort axis, ref ushort cmp_source);

    [DllImport(DllName, EntryPoint = "d2c80_compare_clear_points", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_compare_clear_points(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_compare_add_point", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_compare_add_point(ushort card, int pos, ushort dir, ushort action, int actpara);

    [DllImport(DllName, EntryPoint = "d2c80_compare_get_current_point", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_compare_get_current_point(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_compare_get_points_runned", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_compare_get_points_runned(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_compare_get_points_remained", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_compare_get_points_remained(ushort card);

    //编码器计数功能
    [DllImport(DllName, EntryPoint = "d2c80_get_encoder", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_get_encoder(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_set_encoder", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_encoder(ushort card, int encoder_value);

    [DllImport(DllName, EntryPoint = "d2c80_config_EZ_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_EZ_PIN(ushort card, ushort ez_logic, ushort ez_mode);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_EZ_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_EZ_PIN(ushort card, ref ushort ez_logic, ref ushort ez_mode);

    [DllImport(DllName, EntryPoint = "d2c80_config_LTC_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_LTC_PIN(ushort axis, ushort ltc_logic, ushort ltc_mode);

    [DllImport(DllName, EntryPoint = "d2c80_config_latch_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_latch_mode(ushort cardno, ushort all_enable);

    [DllImport(DllName, EntryPoint = "d2c80_get_latch_value", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_get_latch_value(ushort axis);

    [DllImport(DllName, EntryPoint = "d2c80_get_latch_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_get_latch_flag(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_reset_latch_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_reset_latch_flag(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_get_counter_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_get_counter_flag(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_reset_counter_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_reset_counter_flag(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_reset_clear_flag", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_reset_clear_flag(ushort cardno);

    [DllImport(DllName, EntryPoint = "d2c80_triger_chunnel", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_triger_chunnel(ushort cardno, ushort num);

    [DllImport(DllName, EntryPoint = "d2c80_set_speaker_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_set_speaker_logic(ushort cardno, ushort logic);

    [DllImport(DllName, EntryPoint = "d2c80_get_speaker_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_speaker_logic(ushort cardno, ref ushort logic);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_latch_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_latch_mode(ushort cardno, ref ushort all_enable);

    //软件限位功能
    [DllImport(DllName, EntryPoint = "d2c80_config_softlimit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_config_softlimit(ushort axis, ushort ON_OFF, ushort source_sel, ushort SL_action, int N_limit, int P_limit);

    [DllImport(DllName, EntryPoint = "d2c80_get_config_softlimit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_config_softlimit(ushort axis, ref ushort ON_OFF, ref ushort source_sel, ref ushort SL_action, ref int N_limit, ref int P_limit);

    //连续插补函数
    [DllImport(DllName, EntryPoint = "d2c80_conti_lines", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_lines(ushort axisNum, ushort[] piaxisList, int[] pPosList, ushort posi_mode);

    [DllImport(DllName, EntryPoint = "d2c80_conti_arc", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_arc(ushort[] axis, int[] rel_pos, int[] rel_cen, ushort arc_dir, ushort posi_mode);

    [DllImport(DllName, EntryPoint = "d2c80_conti_restrain_speed", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_restrain_speed(ushort card, double v);

    [DllImport(DllName, EntryPoint = "d2c80_conti_change_speed_ratio", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_change_speed_ratio(ushort card, double percent);

    [DllImport(DllName, EntryPoint = "d2c80_conti_get_current_speed_ratio", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern double d2c80_conti_get_current_speed_ratio(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_set_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_set_mode(ushort card, ushort conti_mode, double conti_vl, double conti_para, double filter);

    [DllImport(DllName, EntryPoint = "d2c80_conti_get_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_get_mode(ushort card, ref ushort conti_mode, ref double conti_vl, ref double conti_para, ref double filter);

    [DllImport(DllName, EntryPoint = "d2c80_conti_open_list", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_open_list(ushort axisNum, ushort[] piaxisList);

    [DllImport(DllName, EntryPoint = "d2c80_conti_close_list", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_close_list(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_check_remain_space", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_check_remain_space(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_decel_stop_list", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_decel_stop_list(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_sudden_stop_list", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_sudden_stop_list(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_pause_list", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_pause_list(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_start_list", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_start_list(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_read_current_mark", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int d2c80_conti_read_current_mark(ushort card);

    [DllImport(DllName, EntryPoint = "d2c80_conti_extern_lines", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_extern_lines(ushort axisNum, ushort[] piaxisListw, int[] pPosList, ushort posi_mode, int imark);

    [DllImport(DllName, EntryPoint = "d2c80_conti_extern_arc", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_conti_extern_arc(ushort[] axis, int[] rel_pos, int[] rel_cen, ushort arc_dir, ushort posi_mode, int imark);

    [DllImport(DllName, EntryPoint = "d2c80_Enable_EL_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_Enable_EL_PIN(ushort axis, ushort enable);

    [DllImport(DllName, EntryPoint = "d2c80_get_Enable_EL_PIN", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern uint d2c80_get_Enable_EL_PIN(ushort axis, ref ushort enable);

    //PC库错误码
    enum ERR_CODE_DMC
    {
        ERR_NOERR = 0,          //成功      
        ERR_UNKNOWN = 1,
        ERR_PARAERR = 2,

        ERR_TIMEOUT = 3,
        ERR_CONTROLLERBUSY = 4,
        ERR_CONNECT_TOOMANY = 5,

        ERR_CONTILINE = 40,
        ERR_CANNOT_CONNECTETH = 8,
        ERR_HANDLEERR = 9,
        ERR_SENDERR = 10,
        ERR_FIRMWAREERR = 12, //固件文件错误
        ERR_FIRMWAR_MISMATCH = 14, //固件不匹配

        ERR_FIRMWARE_INVALID_PARA = 20,  //固件参数错误
        ERR_FIRMWARE_PARA_ERR = 20,  //固件参数错误2
        ERR_FIRMWARE_STATE_ERR = 22, //固件当前状态不允许操作
        ERR_FIRMWARE_LIB_STATE_ERR = 22, //固件当前状态不允许操作2
        ERR_FIRMWARE_CARD_NOT_SUPPORT = 24,  //固件不支持的功能 控制器不支持的功能
        ERR_FIRMWARE_LIB_NOTSUPPORT = 24,    //固件不支持的功能2
    };
}
