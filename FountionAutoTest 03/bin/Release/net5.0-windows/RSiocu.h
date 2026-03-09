/*! \mainpage RSIOCU Library Documentation
 *
 * A number of high-level functions provided by the library greatly reduce the steep learning
 * curve associated with using the C++ RSiocu API. 
*/

#ifdef RS1xn_EXPORTS
#define RS1xn_API __declspec(dllexport)
#else
#define RS1xn_API __declspec(dllimport)
#endif



//---------------------------------------------------------------------
// function: initialize all Controllor Modules
// logPath : Logfile path
// mode    : advanced function(reserved)
//---------------------------------------------------------------------
RS1xn_API int WINAPI IocuRS_Init(char *logPath=NULL, int mode=0); 

//---------------------------------------------------------------------
// function: release all Controllor Modules
//---------------------------------------------------------------------
RS1xn_API void WINAPI IocuRS_Close();

//---------------------------------------------------------------------
// function: get last error message
//---------------------------------------------------------------------
RS1xn_API char* WINAPI IocuRS_GetLastError(void);

RS1xn_API void WINAPI IocuRS_GetLastError2(char *&err);

//---------------------------------------------------------------------
// function: set port
// cuSeq: the sequence of Controllor Module [0,N]
// port : [0,16]. 0: all is closed.
//---------------------------------------------------------------------
RS1xn_API bool WINAPI IocuRS_SetPort(int cuSeq,int port,bool bClose=false);
//---------------------------------------------------------------------
// function: read state
// cuSeq: the sequence of Controllor Module [0,N]
// state[out]: state value.
// swVer[out]: software version
// hwVer[out]: hardware version
//---------------------------------------------------------------------
RS1xn_API bool WINAPI IocuRS_ReadSta(int cuSeq,int &state,char *swVer,char *hwVer);

RS1xn_API void WINAPI MySleep(DWORD dwMs);

RS1xn_API bool WINAPI IocuRS_RTS(int cuSeq,unsigned long &value);//20171022
RS1xn_API bool WINAPI IocuRS_WTS(int cuSeq,char *name, unsigned long value);//20171022 

RS1xn_API char* WINAPI IocuRS_GetPowerStr(int port, int freqMHz);//port:[1,8]

RS1xn_API bool WINAPI IocuRS_GetPower(int cuSeq, int port, int freqMHz, double &power);//port:[1,8]

RS1xn_API void WINAPI IocuRS_GetModel(int &portNum, char *&model, char *&hw, char *&sw, char *&pdate, char *&cdate, char *&ncdate);
RS1xn_API void WINAPI IocuRS_GetModel2(char *&allList);
RS1xn_API void WINAPI IocuRS_Get_List(int &num);
RS1xn_API bool WINAPI IocuRS_Get_Device(char *&sn);

RS1xn_API bool WINAPI IocuRS_GetPower3(int cuSeq, int port, int freqMHz, double power[]);//port:[1,8]//20191129

RS1xn_API bool WINAPI IocuRS_GetRGBI(int ichannel, int &ired, int &igreen, int &iblue, int &intiIntensity, bool autoInit = true);//20210827
RS1xn_API bool WINAPI IocuRS_GetRGBC(int ichannel, int &r, int &g, int &b, int &c, bool autoInit = true);//20210923
RS1xn_API int WINAPI IocuRS_InitCCD();//20210827
RS1xn_API void WINAPI IocuRS_CloseCCD();//20210827
