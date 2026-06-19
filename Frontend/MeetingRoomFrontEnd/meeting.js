const meeting = {
    template: `
    <div>
        <h3>Meeting Room Bookings</h3>

        <button
            type="button"
            class="btn btn-primary m-2 float-end"
            @click="addClick">
            Add Booking
        </button>

        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>Title</th>
                    <th>Meeting Room</th>
                    <th>Start Time</th>
                    <th>End Time</th>
                    <th>Status</th>
                   <th>Options</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="booking in bookings" :key="booking.id">
                    <td>{{ booking.title }}</td>

                    <td>
                          {{
        meetingRooms.find(
            room =>
                room.id?.toLowerCase() ===
                booking.meetingRoomId?.toLowerCase()
        )?.name || booking.meetingRoomId
    }}
                    </td>

                    <td>{{ formatDate(booking.startTime) }}</td>
                    <td>{{ formatDate(booking.endTime) }}</td>
                    <td>{{ formatStatus(booking.bookingStatus) }}</td>

                    <td>
                        <button
                            type="button"
                            class="btn btn-primary btn-sm me-1"
                            @click="editClick(booking)">
                            Edit
                        </button>

                        <button
                            type="button"
                            class="btn btn-danger btn-sm"
                            @click="deleteClick(booking.id)">
                            Delete
                        </button>
                    </td>
                </tr>
            </tbody>
        </table>

        <div
            class="modal fade"
            id="exampleModal"
            tabindex="-1"
            aria-hidden="true">

            <div class="modal-dialog modal-lg modal-dialog-centered">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">
                            {{ modalTitle }}
                        </h5>

                        <button
                            type="button"
                            class="btn-close"
                            data-bs-dismiss="modal">
                        </button>
                    </div>

                    <div class="modal-body">

                        <div class="input-group mb-3">
                            <span class="input-group-text">
                                Meeting Room
                            </span>

                            <select
                                class="form-select"
                                v-model="MeetingRoomId">

                                <option value="">
                                    Select Meeting Room
                                </option>

                                <option
                                    v-for="room in meetingRooms"
                                    :key="room.id"
                                    :value="room.id">

                                    {{ room.name }}
                                    ({{ room.capacity }} seats)

                                </option>

                            </select>
                        </div>

                        <div class="input-group mb-3">
                            <span class="input-group-text">
                                Title
                            </span>

                            <input
                                type="text"
                                class="form-control"
                                v-model="Title">
                        </div>

                        <div class="input-group mb-3">
                            <span class="input-group-text">
                                Start Date & Time
                            </span>

                            <input
                                type="datetime-local"
                                class="form-control"
                                v-model="StartTime">
                        </div>

                        <div class="input-group mb-3">
                            <span class="input-group-text">
                                End Date & Time
                            </span>

                            <input
                                type="datetime-local"
                                class="form-control"
                                v-model="EndTime">
                        </div>

                        <div
                            class="input-group mb-3"
                            v-if="BookingId">

                            <span class="input-group-text">
                                Status
                            </span>

                            <select
                                class="form-select"
                                v-model="BookingStatus">

                                <option :value="0">Pending</option>
                                <option :value="1">Confirmed</option>
                                <option :value="2">Cancelled</option>

                            </select>
                        </div>

                        <button
                            type="button"
                            class="btn btn-success"
                            @click="createClick"
                            v-if="!BookingId">
                            Create
                        </button>

                        <button
                            type="button"
                            class="btn btn-primary"
                            @click="updateClick"
                            v-if="BookingId">
                            Update
                        </button>

                    </div>

                </div>
            </div>
        </div>
    </div>
    `,

    data() {
        return {
            bookings: [],
            meetingRooms: [],

            modalTitle: "",

            BookingId: "",
            MeetingRoomId: "",
            Title: "",
            StartTime: "",
            EndTime: "",
            BookingStatus: 1
        };
    },

    methods: {

        refreshData() {

            axios.get(variables.BOOKING_API_URL)
                .then(response => {
                    this.bookings = response.data;
                })
                .catch(error => {
                    console.error("Booking API Error:", error);
                });
        },

        loadMeetingRooms() {

            axios.get(variables.BOOKINGROOM_API_URL)
                .then(response => {
                    this.meetingRooms = response.data;
                })
                .catch(error => {
                    console.error(
                        "Meeting Room API Error:",
                        error
                    );
                });
        },

        addClick() {

            this.modalTitle = "Add Booking";

            this.BookingId = "";
            this.MeetingRoomId = "";
            this.Title = "";
            this.StartTime = "";
            this.EndTime = "";
            this.BookingStatus = 1;

            const modal = new bootstrap.Modal(
                document.getElementById("exampleModal")
            );

            modal.show();
        },

        editClick(booking) {

            this.modalTitle = "Edit Booking";

            this.BookingId = booking.id;
            this.MeetingRoomId = booking.meetingRoomId;
            this.Title = booking.title;

            this.StartTime = booking.startTime
                ? booking.startTime.substring(0, 16)
                : "";

            this.EndTime = booking.endTime
                ? booking.endTime.substring(0, 16)
                : "";

            this.BookingStatus = booking.bookingStatus;

            const modal = new bootstrap.Modal(
                document.getElementById("exampleModal")
            );

            modal.show();
        },

        createClick() {

            const booking = {
                meetingRoomId: this.MeetingRoomId,
                title: this.Title,
                startTime: new Date(this.StartTime).toISOString(),
                endTime: new Date(this.EndTime).toISOString()
            };

            axios.post(
                variables.BOOKING_API_URL,
                booking
            )
            .then(() => {

                alert("Booking Created Successfully");

                this.refreshData();

                bootstrap.Modal
                    .getInstance(
                        document.getElementById("exampleModal")
                    )
                    .hide();
            })
            .catch(error => {

                console.error(error);

                if (error.response) {
                    console.log(error.response.data);
                }

                alert("Failed to create booking");
            });
        },

        updateClick() {

            const booking = {
                meetingRoomId: this.MeetingRoomId,
                title: this.Title,
                startTime: new Date(this.StartTime).toISOString(),
                endTime: new Date(this.EndTime).toISOString(),
                bookingStatus: parseInt(this.BookingStatus)
            };

            axios.put(
                `${variables.BOOKING_API_URL}/${this.BookingId}`,
                booking
            )
            .then(() => {

                alert("Booking Updated Successfully");

                this.refreshData();

                bootstrap.Modal
                    .getInstance(
                        document.getElementById("exampleModal")
                    )
                    .hide();
            })
            .catch(error => {

                console.error(error);

                if (error.response) {
                    console.log(error.response.data);
                }

                alert("Failed to update booking");
            });
        },

        deleteClick(id) {

            if (!confirm("Are you sure you want to delete this booking?")) {
                return;
            }

            axios.delete(
                `${variables.BOOKING_API_URL}/${id}`
            )
            .then(() => {

                alert("Booking Deleted Successfully");

                this.refreshData();
            })
            .catch(error => {

                console.error(error);

                if (error.response) {
                    console.log(error.response.data);
                }

                alert("Failed to delete booking");
            });
        },

        formatDate(dateValue) {

            if (!dateValue) return "";

            return new Date(dateValue)
                .toLocaleString();
        },
        formatStatus(status) {
            switch (status) {
                case 0:
                    return "Pending";
                case 1:
                    return "Confirmed";
                case 2:
                    return "Cancelled";
                default:
                    return status;
            }
        }
    },

    mounted() {

        this.refreshData();
        this.loadMeetingRooms();
    }
};