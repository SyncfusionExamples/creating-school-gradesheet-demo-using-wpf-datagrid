using Syncfusion.Data.Extensions;
using Syncfusion.UI.Xaml.Grid;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace DataGridWPF
{
    public class GradeSheetViewModel : INotifyPropertyChanged
    {
        private bool _isOpenForHideColumns;
        private bool _isOpenForFilterColumns;
        private bool _isOpenForGroupColumns;
        private bool _isOpenForSortColumns;
        private bool _isOpenForSearch;
        private bool _isOnState;

        private Columns _columns;
        private GroupColumnDescriptions _groupColumns;
        private SortColumnDescriptions _sortColumns;
        private string? _filterText = string.Empty;
        private GridColumnInfo? _selectedColumn;
        private GridColumnInfo? _selectedGroupColumn;
        private GridColumnInfo? _selectedSortColumn;
        private string? _selectedCondition = "Contains";
        private ObservableCollection<Grade> _grades;

        internal FilterChanged? filterTextChanged;
        internal bool IsLoaded;

        /// <summary>
        /// Used to send a Notification while Filter Changed
        /// </summary>
        internal delegate void FilterChanged();

        public ObservableCollection<Grade> Grades
        {
            get
            {
                return _grades;
            }
            set
            {
                _grades = value;
                OnPropertyChanged(nameof(Grades));
            }
        }
        public List<GridColumnInfo> GridColumns { get; set; }
        public List<GridColumnInfo> GridColumnsForGroup { get; set; }
        public List<GridColumnInfo> GridColumnsForFilter { get; set; }
        public List<GridColumnInfo> GridColumnsForSort { get; set; }

        // Commands for open popupto handle columns and data manipulation.
        public ICommand HideColumns { get; set; }
        public ICommand HideAllColumns { get; set; }
        public ICommand ShowAllColumns { get; set; }

        public ICommand FilterColumns { get; set; }
        public ICommand ClearFilter { get; set; }

        public ICommand GroupColumns { get; set; }
        public ICommand ClearGroup { get; set; }

        public ICommand SortColumns { get; set; }
        public ICommand ClearSort { get; set; }

        public List<string> SearchConditions { get; set; }

        public string? SelectedCondition
        {
            get
            {
                return _selectedCondition;
            }
            set
            {
                _selectedCondition = value;
                OnPropertyChanged(nameof(SelectedCondition));
            }
        }

        public GridColumnInfo? SelectedColumn
        {
            get
            {
                return _selectedColumn;
            }
            set
            {
                if (_selectedColumn == value)
                    return;
                _selectedColumn = value;
                OnPropertyChanged(nameof(SelectedColumn));
            }
        }

        public GridColumnInfo? SelectedGroupColumn
        {
            get
            {
                return _selectedGroupColumn;
            }
            set
            {
                if (_selectedGroupColumn == value)
                    return;

                if (IsLoaded)
                {
                    _selectedGroupColumn = value;
                    this.ExecuteAddGrouping();
                }
                OnPropertyChanged(nameof(SelectedGroupColumn));
            }
        }

        public GridColumnInfo? SelectedSortColumn
        {
            get
            {
                return _selectedSortColumn;
            }
            set
            {
                if (IsLoaded)
                {
                    _selectedSortColumn = value;
                    ExecuteAddSorting();
                }
                OnPropertyChanged(nameof(SelectedSortColumn));
            }
        }

        /// <summary>
        /// Gets or sets the value of FilterText and notifies user when value gets changed 
        /// </summary>
        public string? FilterText
        {
            get
            {
                return this._filterText;
            }

            set
            {
                this._filterText = value;
                this.OnFilterTextChanged();
                this.OnPropertyChanged("FilterText");
            }
        }
        public bool IsOpenForHideColumns
        {
            get
            {
                return _isOpenForHideColumns;
            }
            set
            {
                _isOpenForHideColumns = value;
                OnPropertyChanged(nameof(IsOpenForHideColumns));
            }
        }

        public bool IsOpenForFilterColumns
        {
            get
            {
                return _isOpenForFilterColumns;
            }
            set
            {
                _isOpenForFilterColumns = value;
                OnPropertyChanged(nameof(IsOpenForFilterColumns));
            }
        }

        public bool IsOpenForGroupColumns
        {
            get
            {
                return _isOpenForGroupColumns;
            }
            set
            {
                _isOpenForGroupColumns = value;
                OnPropertyChanged(nameof(IsOpenForGroupColumns));
            }

        }

        public bool IsOpenForSortColumns
        {
            get
            {
                return _isOpenForSortColumns;
            }
            set
            {
                _isOpenForSortColumns = value;
                OnPropertyChanged(nameof(IsOpenForSortColumns));
            }
        }

        public bool IsOpenForSearch
        {
            get
            {
                return _isOpenForSearch;
            }
            set
            {
                _isOpenForSearch = value;
                OnPropertyChanged(nameof(IsOpenForSearch));
            }
        }

        public bool IsOnState
        {
            get
            {
                return _isOnState;
            }
            set
            {
                _isOnState = value;
                ExecuteAddSorting();
                OnPropertyChanged(nameof(IsOnState));
            }
        }
        public Columns Columns
        {
            get
            {
                return _columns;
            }
            set
            {
                _columns = value;
                OnPropertyChanged(nameof(Columns));
            }
        }

        public GroupColumnDescriptions GroupColumnDescriptions
        {
            get
            {
                return _groupColumns;
            }
            set
            {
                _groupColumns = value;
                OnPropertyChanged(nameof(GroupColumnDescription));
            }
        }

        public SortColumnDescriptions SortColumnDescriptions
        {
            get
            {
                return _sortColumns;
            }
            set
            {
                if (_sortColumns == value)
                    return;

                _sortColumns = value;
                OnPropertyChanged(nameof(SortColumnDescriptions));
            }
        }
        public GradeSheetViewModel()
        {
            PopulateCollection();
            InitializeColumns();
            InitializeCommands();
            PopulateSearchCriteria();
            InitializeSortGroupColumnDescriptions();
            PopuplateColumnNames();
        }

        string[] studentNames = { "Alice Johnson", "Bob Smith", "Charlie Brown", "Diana Prince", "Evan Davis",
                                  "Faith Wilson", "George Harris", "Helen Moore", "Ian Clark", "Jenny Lewis",
                                  "Kyle Robinson", "Laura Scott", "Martin King", "Nina Adams", "Oscar Perez",
                                  "Paula Turner", "Quincy Bell", "Rachel Cox", "Steven Wright", "Tracy Mills" };

        int[] studentIDs = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

        string[] subjectNames = { "Math", "Science", "History", "English", "Art" };

        // Arrays for grade properties (length should match the number of students * subjects for expanded data)
        int[] assignmentScores = { 90, 78, 85, 92, 88, 95, 80, 86, 81, 82, 88, 79, 84, 92, 80, 90, 83, 87, 91, 85 };
        int[] quizScores = { 85, 82, 80, 88, 80, 90, 75, 87, 84, 79, 91, 82, 88, 90, 81, 92, 86, 89, 87, 88 };
        int[] examScores = { 88, 80, 87, 91, 85, 93, 79, 89, 86, 81, 89, 83, 87, 95, 83, 88, 85, 86, 88, 84 };
        int[] projectScores = { 92, 85, 90, 95, 87, 97, 83, 88, 90, 84, 92, 85, 89, 94, 86, 91, 88, 90, 93, 89 };
        string[] comments = {
            "Excellent performance", "Needs improvement", "Good effort", "Outstanding", "Satisfactory",
            "Great participation", "Study more", "Consistent work", "Keep up the good work", "Focus more",
            "Excellent progress", "Shows interest", "Needs more practice", "Impressive work", "Catch up on assignments",
            "Solid understanding", "Achieved beyond expectations", "Room for improvement", "Good participation", "Well done"
        };
        private void PopulateCollection()
        {
            // Populate Grades collection
            Grades = new ObservableCollection<Grade>();
            for (int i = 0; i < studentNames.Length; i++)
            {
                Grades.Add(new Grade
                {
                    ID = studentIDs[i],
                    StudentName = studentNames[i],
                    SubjectName = subjectNames[i % subjectNames.Length],
                    AssignmentScore = assignmentScores[i],
                    QuizScore = quizScores[i],
                    ExamScore = examScores[i],
                    ProjectScore = projectScores[i],
                    Comments = comments[i],
                });
            }
        }
        private void InitializeSortGroupColumnDescriptions()
        {
            SortColumnDescriptions = new SortColumnDescriptions();
            GroupColumnDescriptions = new GroupColumnDescriptions();
        }
        private void PopuplateColumnNames()
        {
            var type = typeof(Grade);
            var properties = type.GetProperties();
            GridColumns = new List<GridColumnInfo>();
            GridColumnsForFilter = new List<GridColumnInfo>();
            GridColumnsForGroup = new List<GridColumnInfo>();
            GridColumnsForSort = new List<GridColumnInfo>();
            GridColumnsForFilter.Add(new GridColumnInfo() { Name = "All Columns", DisplayName = "All Columns" });
            _columns.ForEach(o =>
            {
                var column = new GridColumnInfo() { Name = o.MappingName, DisplayName = o.HeaderText };
                GridColumns.Add(column);
                column.PropertyChanged += OnIsCheckedChanged;
            });
            GridColumnsForFilter.AddRange(GridColumns);
            GridColumnsForGroup.AddRange(GridColumns);
            GridColumnsForSort.AddRange(GridColumns);
            GridColumns.RemoveAt(0);
            GridColumnsForFilter.Remove(GridColumnsForFilter.FirstOrDefault(o => o.Name == "StudentID"));
            GridColumnsForFilter.Remove(GridColumnsForFilter.FirstOrDefault(o => o.Name == "Grade"));
            SelectedColumn = GridColumnsForFilter.FirstOrDefault();
            SelectedGroupColumn = GridColumnsForGroup.FirstOrDefault();
            SelectedSortColumn = GridColumnsForSort.FirstOrDefault();
        }

        private void PopulateSearchCriteria()
        {
            SearchConditions = new List<string>
            {
                "Contains",
                "Equals",
                "Does Not Equal",
            };
        }

        private void OnIsCheckedChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "IsChecked")
            {
                var column = sender as GridColumnInfo;
                _columns.First(o => o.MappingName == column.Name).IsHidden = column.IsChecked;
            }
        }

        private void InitializeColumns()
        {
            _columns = new Columns();
            var studentNameIdUnboundColumn = new GridUnBoundColumn
            {
                MappingName = "StudentID",
                HeaderText = "Student ID"
            };
            _columns.Add(studentNameIdUnboundColumn);
            var studentIdColumn = new GridTextColumn
            {
                
                MappingName = "ID",
                HeaderText = "ID"
            };
            _columns.Add(studentIdColumn);
            var studentNameColumn = new GridTextColumn
            {
                MappingName = "StudentName",
                HeaderText = "Student Name"
            };
            _columns.Add(studentNameColumn);
            var courseNameColumn = new GridTextColumn
            {
                MappingName = "SubjectName",
                HeaderText = "Course Name"
            };
            _columns.Add(courseNameColumn);
            var assignmentScoreColumn = new GridNumericColumn
            {
                MappingName = "AssignmentScore",
                HeaderText = "Assignment Score"
            };
            _columns.Add(assignmentScoreColumn);
            var quizScoreColumn = new GridNumericColumn
            {
                MappingName = "QuizScore",
                HeaderText = "Quiz Score"
            };
            _columns.Add(quizScoreColumn);
            var examScoreColumn = new GridNumericColumn
            {
                MappingName = "ExamScore",
                HeaderText = "Exam Score"
            };
            _columns.Add(examScoreColumn);
            var projectScoreColumn = new GridNumericColumn
            {
                MappingName = "ProjectScore",
                HeaderText = "Project Score"
            };
            _columns.Add(projectScoreColumn);
            var gradeColumn = new GridUnBoundColumn
            {
                MappingName = "Grade",
                HeaderText = "Grade"
            };
            _columns.Add(gradeColumn);
            var commentsColumn = new GridTextColumn
            {
                MappingName = "Comments",
                HeaderText = "Comments"
            };
            _columns.Add(commentsColumn);
        }

        private void InitializeCommands()
        {
            HideColumns = new RelayCommand(_=>ExecuteHideColumns());
            ShowAllColumns = new RelayCommand(_=>ExecuteShowAllColumns());
            HideAllColumns = new RelayCommand(_=>ExecuteHideAllColumns());

            FilterColumns = new RelayCommand(_=>ExecuteFilterColumns());
            ClearFilter = new RelayCommand(_=>ExecuteClearFilter());
            GroupColumns = new RelayCommand(_=>ExecuteGroupColumns());
            ClearGroup = new RelayCommand(_=>ExecuteClearGroups());
            SortColumns = new RelayCommand(_=>ExecuteSortColumns());
            ClearSort = new RelayCommand(_=>ExecuteClearSorts());
        }

        // sorting
        private void ExecuteSortColumns()
        {
            IsOpenForSortColumns = true;
        }
        private void ExecuteClearSorts()
        {
            SortColumnDescriptions.Clear();

            SelectedSortColumn = null;

            Application.Current?.Dispatcher.Invoke(() =>
            {
                IsOpenForSortColumns = false;
            });
        }

        private void ExecuteAddSorting()
        {
            if (SelectedSortColumn != null)
            {
                SortColumnDescriptions.Clear();
                var sortColumnDescription = new SortColumnDescription() { ColumnName = this.SelectedSortColumn.Name, SortDirection = IsOnState ? ListSortDirection.Ascending : ListSortDirection.Descending };

                var tempCollection = new SortColumnDescriptions();
                tempCollection.Add(sortColumnDescription);
                SortColumnDescriptions = tempCollection;
            }

            IsOpenForSortColumns = false;
        }

        // Grouping
        private void ExecuteGroupColumns()
        {
            IsOpenForGroupColumns = true;
        }
        private void ExecuteClearGroups()
        {
            if (GroupColumnDescriptions == null)
                return;
            GroupColumnDescriptions.Clear();

            SelectedGroupColumn = null;

            Application.Current?.Dispatcher.Invoke(() =>
            {
                IsOpenForGroupColumns = false;
            });
        }

        private void ExecuteAddGrouping()
        {
            if (SelectedGroupColumn != null)
            {
                GroupColumnDescriptions.Clear();
                var groupColumnDescription = new GroupColumnDescription() { ColumnName = this.SelectedGroupColumn.Name };
                GroupColumnDescriptions.Add(groupColumnDescription);
            }

            IsOpenForGroupColumns = false;
        }

        // Show/Hide columns
        private void ExecuteHideColumns()
        {
            IsOpenForHideColumns = true;
        }

        private void ExecuteHideAllColumns()
        {
            foreach (var item in _columns)
            {
                if (item.MappingName == "StudentID")
                    continue;
                item.IsHidden = true;
            }
            foreach (var item in GridColumns)
            {
                item.IsChecked = true;
                //item.OnPropertyChanged("IsChecked");
            }

            IsOpenForHideColumns = false;
        }

        private void ExecuteShowAllColumns()
        {
            foreach (var item in _columns)
            {
                if (item.MappingName == "StudentID")
                    continue;
                item.IsHidden = false;
            }
            foreach (var item in GridColumns)
            {
                item.IsChecked = false;
                //item.OnPropertyChanged("IsChecked");
            }

            IsOpenForHideColumns = false;
        }

        // Filtering
        private void ExecuteClearFilter()
        {
            SelectedCondition = null;
            SelectedColumn = null;
            FilterText = string.Empty;
            Application.Current?.Dispatcher.Invoke(() =>
            {
                IsOpenForFilterColumns = false;
            });
        }

        private void ExecuteFilterColumns()
        {
            if (IsOpenForFilterColumns)
                IsOpenForFilterColumns = false;
            else
                IsOpenForFilterColumns = true;
        }

        /// <summary>
        /// Returns true if the record should be visible in the filtered view.
        /// </summary>
        /// <param name="o">object type parameter</param>
        /// <returns>true or false value</returns>
        public bool FilterRecords(object o)
        {
            if (SelectedColumn == null && string.IsNullOrEmpty(this.SelectedCondition))
                return true;

            double res;
            bool checkNumeric = double.TryParse(this.FilterText, out res);
            var item = o as Grade;
            if (item != null && SelectedColumn != null)
            {
                if (checkNumeric && !this.SelectedColumn.Name!.Equals("All Columns") && !this.SelectedCondition!.Equals("Contains"))
                {
                    bool result = this.MakeNumericFilter(item, this.SelectedColumn.Name, this.SelectedCondition);
                    return result;
                }
                else if (this.SelectedColumn.Name!.Equals("All Columns"))
                {
                    if (item.ID!.ToString().ToLower().Contains(this.FilterText!.ToLower()) ||
                        item.StudentName!.ToString().ToLower().Contains(this.FilterText.ToLower()) ||
                        item.SubjectName!.ToString().ToLower().Contains(this.FilterText.ToLower()) ||
                        item.AssignmentScore!.ToString().ToLower().Contains(this.FilterText.ToLower()) ||
                        item.QuizScore!.ToString().ToLower().Contains(this.FilterText.ToLower()) ||
                        item.ExamScore!.ToString().ToLower().Contains(this.FilterText.ToLower()) ||
                        item.ProjectScore!.ToString().ToLower().Contains(this.FilterText.ToLower()) ||
                        item.Comments!.ToString().ToLower().Contains(this.FilterText.ToLower()))
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    bool result = this.MakeStringFilter(item, this.SelectedColumn.Name, this.SelectedCondition!);
                    return result;
                }
            }
            return false;
        }

        private void OnFilterTextChanged()
        {
            if (this.filterTextChanged != null)
            {
                this.filterTextChanged();
            }
        }

        private bool MakeStringFilter(Grade o, string option, string condition)
        {
            string exact = option switch
            {
                nameof(Grade.StudentName) => o.StudentName,
                nameof(Grade.SubjectName) => o.SubjectName,
                nameof(Grade.Comments) => o.Comments,
                _ => string.Empty
            };
            string text = this.FilterText?.Trim() ?? string.Empty;
            return condition switch
            {
                "Contains" => exact.Contains(text, StringComparison.OrdinalIgnoreCase),
                "Equals" => string.Equals(exact, text, StringComparison.OrdinalIgnoreCase),
                "Does Not Equal" => !string.Equals(exact, text, StringComparison.OrdinalIgnoreCase),
                _ => false
            };
        }

        private bool MakeNumericFilter(Grade o, string option, string condition)
        {
            if (!double.TryParse(this.FilterText, NumberStyles.Any, CultureInfo.CurrentCulture, out var target))
                return false;
            double value = option switch
            {
                nameof(Grade.AssignmentScore) => o.AssignmentScore,
                nameof(Grade.QuizScore) => o.QuizScore,
                nameof(Grade.ExamScore) => o.ExamScore,
                nameof(Grade.ProjectScore) => o.ProjectScore,
                _ => double.NaN
            };
            return condition switch
            {
                "Contains" => value.ToString().Contains(target.ToString()),
                "Equals" => value.Equals(target),
                "Does Not Equal" => !value.Equals(target),
                _ => false
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
