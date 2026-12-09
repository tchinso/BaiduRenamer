using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace BaiduRenamer
{
    // Windows associates execution state with the calling thread, so acquire and
    // dispose this guard on the same worker thread.
    internal sealed class PowerInhibition : IDisposable
    {
        private const uint EsSystemRequired = 0x00000001;
        private const uint EsDisplayRequired = 0x00000002;
        private const uint EsContinuous = 0x80000000;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint flags);

        private bool active;

        private PowerInhibition()
        {
            active = true;
        }

        public static PowerInhibition Acquire()
        {
            if (SetThreadExecutionState(EsContinuous | EsSystemRequired | EsDisplayRequired) == 0)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "화면 꺼짐 및 절전 방지를 설정하지 못했습니다.");
            }
            return new PowerInhibition();
        }

        public void Dispose()
        {
            if (active)
            {
                SetThreadExecutionState(EsContinuous);
                active = false;
            }
        }
    }
}
