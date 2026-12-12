using System;
using System.Collections.Generic;
using DevExpress.Xpf.Grid;
using FileExplorer.Core;
using FileExplorer.Model;

namespace FileExplorer.Controls
{
    public partial class FileRenameControl : GridControl
    {
        private HashSet<Int32> ManuallyEditedRowIndexList = new HashSet<Int32>();

        public FileRenameControl()
        {
            InitializeComponent();

            CustomColumnSort += (s, e) =>
            {
                this.NaturalSort(e, false);
            };

            CustomUnboundColumnData += (s, e) =>
            {
                if (e.IsGetData && e.Column.FieldName == "RowNumber")
                {
					e.Value = e.Source.GetRowHandleByListIndex(e.ListSourceRowIndex) + 1;
                    return;
				}

				FileModel fileModel = GetRowByListIndex(e.ListSourceRowIndex) as FileModel;
                if (fileModel == null)
                    return;

				if (e.Column.FieldName == "NewName")
                {
					if (e.IsSetData)
					{
						if (!ManuallyEditedRowIndexList.Contains(e.ListSourceRowIndex))
							ManuallyEditedRowIndexList.Add(e.ListSourceRowIndex);

						fileModel.Tag = e.Value;
					}
					else if (e.IsGetData)
					{
						if (ManuallyEditedRowIndexList.Contains(e.ListSourceRowIndex))
							e.Value = fileModel.Tag;
						else
							fileModel.Tag = e.Value;
					}
				}
				else if (e.IsGetData && fileModel.IsMedia && fileModel.MediaProperties is IDictionary<string, object> properties)
                {
                    if (properties.ContainsKey(e.Column.FieldName))
                    {
                        object value = properties[e.Column.FieldName];
                        e.Value = value is TimeSpan timeSpan ? timeSpan.ToString(@"hh\.mm\.ss") : value;
                    }
				}
			};
        }

        private void OnValidate(object sender, GridCellValidationEventArgs e)
        {
            if (e.Column.FieldName == "NewName" && e.CellValue != null)
            {
                string newName = e.CellValue.ToString();
                if (newName.ContainsInvalidFileNameCharacters())
                    e.SetError(Properties.Resources.InvalidFileNameMessage);
            }
        }
    }
}
