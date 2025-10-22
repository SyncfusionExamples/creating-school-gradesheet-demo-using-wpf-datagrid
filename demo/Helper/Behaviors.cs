using Microsoft.Xaml.Behaviors;
using Syncfusion.UI.Xaml.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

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
            var viewModel = dataGrid.DataContext as GradeSheetViewModel;
            if (e.Column.MappingName == "Grade")
                e.Value = viewModel.Grades.FirstOrDefault(o => o.ID == (e.Record as Grade).ID).CalculateFinalGrade();
            else if (e.Column.MappingName == "StudentID")
            {
                var grade = viewModel.Grades.FirstOrDefault(o => o.ID == (e.Record as Grade).ID);
                e.Value = grade.StudentName + " - " + grade.ID;
            }
        }

        private void DataGrid_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            gradeSheetViewModel = dataGrid.DataContext as GradeSheetViewModel;
            gradeSheetViewModel.IsLoaded = true;
            gradeSheetViewModel.Filtertextchanged += this.OnFilterChanged;
        }
        public void OnFilterChanged()
        {
            if (this.dataGrid!.View != null)
            {
                this.dataGrid.View.Filter = this.gradeSheetViewModel!.FilterRecords;
                this.dataGrid.View.RefreshFilter();
            }
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            dataGrid.Loaded -= DataGrid_Loaded;
            dataGrid.QueryUnboundColumnValue -= DataGrid_QueryUnboundColumnValue;
            gradeSheetViewModel.Filtertextchanged -= this.OnFilterChanged;
            gradeSheetViewModel = null;
        }
    }
}
