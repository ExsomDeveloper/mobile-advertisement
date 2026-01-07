using System.Collections;

namespace Exsom.Advertisement
{
    public interface ITimerHandler
    {
        public void Initialize();
        public IEnumerator Execute();
    }
}