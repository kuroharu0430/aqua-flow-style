using BlazorApp.Core.Enums;
using BlazorApp.Core.Model;
using BlazorApp.Core.Model.SnapShots;
using BlazorApp.Model.SnapShot;
using System.ComponentModel;

namespace BlazorApp.ViewModel
{
    public class TestPerson : ITrackable<TestPerson>
    {
        public LayoutStatus LayoutStatus { get; set; } = LayoutStatus.Modified;

        public bool IsDone { get; set; } = false;
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Hobby { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public string Memo { get; set; } = string.Empty;

        #region UI状態
        public EditableState EditableState { get; set; } = EditableState.Neutral;
        #endregion

        #region ITrackable実装
        public TestPerson Prev { get; set; } = null!;

        public TestPerson DeepCopy()
        {
            return new TestPerson
            {
                IsDone = IsDone,
                Name = Name,
                Age = Age,
                Address = Address,
                Company = Company,
                Department = Department,
                Hobby = Hobby,
                Email = Email,
                Birthday = Birthday,
                Memo = Memo,
                EditableState= EditableState
            };
        }
        public void CopyFrom(TestPerson other)
        {
            IsDone = other.IsDone;
            Name = other.Name;
            Age = other.Age;
            Address = other.Address;
            Company = other.Company;
            Department = other.Department;
            Hobby = other.Hobby;
            Email = other.Email;
            Birthday = other.Birthday;
            Memo = other.Memo;
            Memo = other.Memo;
            EditableState = other.EditableState;
        }

        public IReversible CreateSnapShot()
        {
            // 次のためにPrevを更新
            Prev = DeepCopy();
            return new Snapshot<TestPerson>(
                UndoActionType.Modifyed,
                this,
                this.LayoutStatus,
                Prev
            );
        }
        #endregion
    }
    /// <summary>
    /// 編集可能か、編集対象か
    /// </summary>
    public enum EditableState
    {
        Neutral,
        Target,
        Locked
    }
}
