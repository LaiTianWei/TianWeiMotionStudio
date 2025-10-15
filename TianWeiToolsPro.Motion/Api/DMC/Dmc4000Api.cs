using System.Runtime.InteropServices;
using System.Text;

namespace TianWeiToolsPro.Motion.Api.DMC;


/// <summary>雷赛DMC4000运动控制卡Api </summary>
public class Dmc4000Api
{
    private const string DllName = "w8000.dll";

    #region DMC4000_API 基础功能

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_initial_neta(ref short cards, StringBuilder ip_address);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_close();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_pls_outmode(short axis, short pulse_mode);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_tv_move(short axis, double start_vel, double max_vel, double t_acc);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_sv_move(short axis, double start_vel, double max_vel, double t_acc, double t_s_acc);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_del_stop(short axis, double t_dec);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_imd_stop(short axis);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_tr_move(short axis, double distance, double start_vel, double max_vel, double t_acc, double t_dec);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_ta_move(short axis, double position, double start_vel, double max_vel, double t_acc, double t_dec);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_tr_line2(short card_no, short[] axis_array, double x_distance, double y_distance, double start_vel, double max_vel, double t_acc, double t_dec);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_ta_line2(short total_axis, short[] axis_array, double x_postion, double y_postion, double start_vel, double max_vel, double t_acc, double t_dec);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_home_config(short axis, short home_mode, short org_logic, short ez_logic, short ez_count, short erc_out);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_home_move(short axis, double start_vel, double max_vel, double t_acc);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_motion_done(short axis);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_alm(short axis, short alm_logic, short alm_mode);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_el(short axis, short el_mode);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_inp(short axis, short inp_enable, short inp_logic);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_erc(short axis, short erc_logic, short erc_on_time);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_servoon(short axis, short on_off);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_sd(short axis, short sd_enable, short sd_logic, short sd_mode);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_emg(short card, short emg_enable, short emg_logic);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_ercon(short axis, short sel);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_servo_status(short axis, ref int status);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_rdy_status(short axis, ref int ready_status);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_alm_status(short axis, ref int alm_status);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_inp_status(short axis, ref int inp_status);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_command(short axis, ref int cmd);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_command(short axis, int cmd);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_position(short axis, ref double postion);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_position(short axis, double postion);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_pls_iptmode(short axis, short mode, short logic);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_ez(short axis, short ez_logic, short ez_mode);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_reset_clear_flag(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_latch_flag(short card_no, ref int flag);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_io_status(short axis, ref short axis_status);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_do_bit(short card_no, short io_number, short io_level);


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_do_bit(short card_no, short io_number, ref int io_level);


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_di_bit(short card, short io, ref int io_level);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_v_change(short axis, double new_vel, double tacc);


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_fix_speed_range(short axis, double max_vel);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_enable(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_disable(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_jog_tv_move(short axis, double start_vel, double max_vel, double acc);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_jog_del_stop(short axis);


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_profile(short card_no, ref double low_speed, ref double middle_speed, ref double high_speed, ref double acc);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_config(short card_no, ref short min_value, ref short max_value);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_precise(short card_no, ref double precise);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_deadband(short card_no, ref double dead_band);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_save_para(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_load_para(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_load_default_para(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_reg(short card_no, uint id, uint value);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_reg(short card_no, uint id, ref uint value);


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_get_current_speed(short axis, ref double speed);
    #endregion


    #region Joystick_Api 摇杆功能


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_set_joy_emg(short card_no, short enable, short logic);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_get_if_connceted(short card_no, ref short connect_flag);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_profile(short card_no, double[] low_speed, double[] mid_speed, double[] high_speed, double[] acc);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_joglen(short card_no, short[] low_distance, short[] mid_distance, short[] high_distance);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_deadband(short card_no, double[] dead_band);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_get_checkdata(short card_no, short id, short[] data);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_allconfig(short card_no, short[] min_value, short[] mid_value, short[] max_value, short[] reserve_flag);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_set_softlimit(short card_no, short[] enable_soft_limit, double[] positive_limit, double[] negative_limit);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_enable_check(short card_no);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_joybox_disable_check(short card_no);


    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_GetControllerState(short card_no, ref int state);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    public static extern short w8000_emg_stop();

    #endregion
}
