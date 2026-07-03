using Microsoft.Xaml.Behaviors;
using Syncfusion.UI.Xaml.Grid;

namespace DataGridWPF
{
    public class DataGridBehavior : Behavior<SfDataGrid>
    {
        SfDataGrid dataGrid;
        GradeSheetViewModel gradeSheetViewModel;
        protected override void OnAttached()
        {
            base.OnAttached();
            dataGrid = AssociatedObject;
            dataGrid.Loaded += DataGrid_Loaded;
            dataGrid.QueryUnboundColumnValue += DataGrid_QueryUnboundColumnValue;
        }

        private void DataGrid_QueryUnboundColumnValue(object? sender, GridUnboundColumnEventsArgs e)
        {
            var grade = e.Record as Grade;
            if (e.Column.MappingName == "Grade")
                e.Value = grade?.CalculateFinalGrade();
            else if (e.Column.MappingName == "StudentID")
            {
                e.Value = grade?.StudentName + " - " + grade?.ID;
            }
        }

        private void DataGrid_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            gradeSheetViewModel = this.dataGrid.DataContext as GradeSheetViewModel;
            gradeSheetViewModel.IsLoaded = true;
            this.dataGrid.View.Filter = this.gradeSheetViewModel!.FilterRecords;
            gradeSheetViewModel.filterTextChanged += this.OnFilterChanged;
        }
        private void OnFilterChanged()
        {
            if (this.dataGrid!.View != null)
            {
                this.dataGrid.View.RefreshFilter();
            }
        }

        protected override void OnDetaching()
        {
            dataGrid.Loaded -= DataGrid_Loaded;
            dataGrid.QueryUnboundColumnValue -= DataGrid_QueryUnboundColumnValue;
            gradeSheetViewModel.filterTextChanged -= this.OnFilterChanged;
            gradeSheetViewModel = null;
            base.OnDetaching();
        }
    }
}
