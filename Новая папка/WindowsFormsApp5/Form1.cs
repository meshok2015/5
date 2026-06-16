using System;
using System.Data;
using System.Windows.Forms;
using WindowsFormsApp5.examDataSet1TableAdapters;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        private readonly examDataSet1 ds = new examDataSet1();
        private readonly roomTableAdapter roomAdapter = new roomTableAdapter();
        private readonly clientTableAdapter clientAdapter = new clientTableAdapter();
        private readonly hotel_resourceTableAdapter resourceAdapter = new hotel_resourceTableAdapter();
        private readonly TableAdapterManager manager = new TableAdapterManager();

        public Form1()
        {
            InitializeComponent();

            manager.roomTableAdapter = roomAdapter;
            manager.clientTableAdapter = clientAdapter;
            manager.hotel_resourceTableAdapter = resourceAdapter;
            manager.UpdateOrder = TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshAll(sender, e);
        }

        private void RefreshAll(object sender, EventArgs e)
        {
            try
            {
                ds.EnforceConstraints = false;
                ds.Clear();

                roomAdapter.Fill(ds.room);
                resourceAdapter.Fill(ds.hotel_resource);
                clientAdapter.Fill(ds.client);

                ds.EnforceConstraints = true;

                gridRooms.DataSource = ds.room;
                gridBooking.DataSource = ds.client;
                gridResources.DataSource = ds.hotel_resource;

                LoadResourceCombo();
                ShowOccupancy();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BookRoomAndResource(object sender, EventArgs e)
        {
            try
            {
                if (txtClientPhone.Text.Trim() == "" || txtBookingRoomNumber.Text.Trim() == "")
                {
                    MessageBox.Show("Введите телефон клиента и номер комнаты.");
                    return;
                }

                DateTime roomStart = dtRoomStart.Value.Date;
                DateTime roomEnd = dtRoomEnd.Value.Date;

                if (roomEnd <= roomStart)
                {
                    MessageBox.Show("Дата окончания брони номера должна быть позже даты начала.");
                    return;
                }

                DataRow room = FindRoom(txtBookingRoomNumber.Text.Trim());

                if (room == null)
                {
                    MessageBox.Show("Номер не найден в базе данных.");
                    return;
                }

                if (Convert.ToBoolean(room["reservation_room"]))
                {
                    MessageBox.Show("Этот номер уже занят.");
                    return;
                }

                DataRow resource = null;

                if (cmbResource.SelectedValue != null && cmbResource.SelectedValue != DBNull.Value)
                {
                    DateTime resourceStart = dtResourceStart.Value;
                    DateTime resourceEnd = dtResourceEnd.Value;

                    if (resourceEnd <= resourceStart)
                    {
                        MessageBox.Show("Окончание бронирования ресурса должно быть позже начала.");
                        return;
                    }

                    resource = FindById(ds.hotel_resource, "id_resource", Convert.ToInt32(cmbResource.SelectedValue));

                    if (resource == null || Convert.ToBoolean(resource["reservation_resource"]))
                    {
                        MessageBox.Show("Выбранный ресурс уже занят или не найден.");
                        return;
                    }

                    resource["reservation_resource"] = true;
                    resource["reservation_start"] = resourceStart;
                    resource["reservation_end"] = resourceEnd;
                }

                room["reservation_room"] = true;
                room["reservation_start"] = roomStart;
                room["reservation_end"] = roomEnd;

                DataRow client = ds.client.NewRow();
                client["client_name"] = txtClientName.Text.Trim();
                client["telephone"] = txtClientPhone.Text.Trim();
                client["id_room"] = room["id_room"];
                client["id_resource"] = resource == null ? (object)DBNull.Value : resource["id_resource"];
                ds.client.Rows.Add(client);

                SaveChanges();
                ClearBookingFields();
                RefreshAll(sender, e);

                MessageBox.Show("Бронирование выполнено.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка бронирования", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FreeSelectedRoom(object sender, EventArgs e)
        {
            try
            {
                if (gridRooms.CurrentRow == null) return;

                int roomId = Convert.ToInt32(gridRooms.CurrentRow.Cells["id_room"].Value);
                DataRow room = FindById(ds.room, "id_room", roomId);

                if (room == null) return;

                foreach (DataRow client in ds.client.Rows)
                {
                    if (client.RowState == DataRowState.Deleted) continue;

                    if (client["id_room"] != DBNull.Value && Convert.ToInt32(client["id_room"]) == roomId)
                    {
                        if (client["id_resource"] != DBNull.Value)
                        {
                            DataRow resource = FindById(ds.hotel_resource, "id_resource", Convert.ToInt32(client["id_resource"]));
                            if (resource != null) ClearResource(resource);
                        }

                        client["id_room"] = DBNull.Value;
                        client["id_resource"] = DBNull.Value;
                    }
                }

                room["reservation_room"] = false;
                room["reservation_start"] = DBNull.Value;
                room["reservation_end"] = DBNull.Value;

                SaveChanges();
                RefreshAll(sender, e);

                MessageBox.Show("Номер освобожден.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка освобождения номера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FreeSelectedResource(object sender, EventArgs e)
        {
            try
            {
                if (gridResources.CurrentRow == null) return;

                int resourceId = Convert.ToInt32(gridResources.CurrentRow.Cells["id_resource"].Value);
                DataRow resource = FindById(ds.hotel_resource, "id_resource", resourceId);

                if (resource == null) return;

                ClearResource(resource);

                foreach (DataRow client in ds.client.Rows)
                {
                    if (client.RowState == DataRowState.Deleted) continue;

                    if (client["id_resource"] != DBNull.Value && Convert.ToInt32(client["id_resource"]) == resourceId)
                    {
                        client["id_resource"] = DBNull.Value;
                    }
                }

                SaveChanges();
                RefreshAll(sender, e);

                MessageBox.Show("Ресурс освобожден.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка освобождения ресурса", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearResource(DataRow resource)
        {
            resource["reservation_resource"] = false;
            resource["reservation_start"] = DBNull.Value;
            resource["reservation_end"] = DBNull.Value;
        }

        private void SaveChanges()
        {
            Validate();
            manager.UpdateAll(ds);
        }

        private void LoadResourceCombo()
        {
            DataTable table = new DataTable();
            table.Columns.Add("id_resource", typeof(int));
            table.Columns.Add("resource_name", typeof(string));

            table.Rows.Add(DBNull.Value, "Без ресурса");

            foreach (DataRow row in ds.hotel_resource.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                if (!Convert.ToBoolean(row["reservation_resource"]))
                {
                    table.Rows.Add(row["id_resource"], row["resource_name"]);
                }
            }

            cmbResource.DisplayMember = "resource_name";
            cmbResource.ValueMember = "id_resource";
            cmbResource.DataSource = table;
        }

        private DataRow FindRoom(string roomNumber)
        {
            foreach (DataRow row in ds.room.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (Convert.ToString(row["room_number"]) == roomNumber) return row;
            }

            return null;
        }

        private DataRow FindById(DataTable table, string columnName, int id)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (Convert.ToInt32(row[columnName]) == id) return row;
            }

            return null;
        }

        private void ShowOccupancy()
        {
            int total = 0;
            int reserved = 0;

            foreach (DataRow row in ds.room.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                total++;
                if (Convert.ToBoolean(row["reservation_room"])) reserved++;
            }

            lblOccupancy.Text = "Учет загрузки номерного фонда" + Environment.NewLine +
                                "Всего номеров: " + total + Environment.NewLine +
                                "Занято: " + reserved + Environment.NewLine +
                                "Свободно: " + (total - reserved);
        }

        private void ClearBookingFields()
        {
            txtClientName.Clear();
            txtClientPhone.Clear();
            txtBookingRoomNumber.Clear();
        }
    }
}
