# creating-school-gradesheet-demo-using-wpf-datagrid
This example demonstrates how to create School Gradesheet application using WPF DataGrid.

```XML
<syncfusion:SfDataGrid Grid.Row="1"
                       x:Name="dataGrid"
                       ColumnSizer="SizeToHeader"
                       SortColumnDescriptions="{Binding SortColumnDescriptions}"
                       GroupColumnDescriptions="{Binding GroupColumnDescriptions}"
                       AutoGenerateColumnsMode="None"
                       AutoExpandGroups="True"
                       Columns="{Binding Columns}"
                       FrozenColumnCount="1"
                       AllowTriStateSorting="True"
                       ItemsSource="{Binding Grades}">
    <behaviors:Interaction.Behaviors>
        <local:DataGridBehavior/>
    </behaviors:Interaction.Behaviors>
</syncfusion:SfDataGrid>
```
```C#
```

Take a moment to peruse the following user guidelines, to learn more about code examples.
[WPF DataGrid - Sorting](https://help.syncfusion.com/wpf/datagrid/sorting)
[WPF DataGrid - Grouping](https://help.syncfusion.com/wpf/datagrid/grouping)
[WPF DataGrid - Filtering](https://help.syncfusion.com/wpf/datagrid/filtering)