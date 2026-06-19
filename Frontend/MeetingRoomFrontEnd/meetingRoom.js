const meetingRoom = {
    template: `
    <div>
        <h3>Meeting Rooms</h3>

        <button
            type="button"
            class="btn btn-primary m-2 float-end"
            @click="addClick">
            Add Meeting Room
        </button>

        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>Room Name</th>
                    <th>Capacity</th>
                    <th>Options</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="room in meetingRooms" :key="room.id">
                    <td>{{ room.name }}</td>
                    <td>{{ room.capacity }}</td>
                    <td>

                        <button
                            type="button"
                            class="btn btn-primary btn-sm me-1"
                            @click="editClick(room)">
                            Edit
                        </button>

                        <button
                            type="button"
                            class="btn btn-danger btn-sm"
                            @click="deleteClick(room.id)">
                            Delete
                        </button>

                    </td>
                </tr>
            </tbody>
        </table>

        <div class="modal fade"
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
                                Meeting Room Name
                            </span>

                            <input
                                type="text"
                                class="form-control"
                                v-model="MeetingName">
                        </div>

                        <div class="input-group mb-3">
                            <span class="input-group-text">
                                Capacity
                            </span>

                            <input
                                type="number"
                                class="form-control"
                                v-model="Capacity">
                        </div>

                        <button
                            type="button"
                            class="btn btn-success"
                            @click="createClick"
                            v-if="MeetingRoomId === 0">
                            Create
                        </button>

                        <button
                            type="button"
                            class="btn btn-primary"
                            @click="updateClick"
                            v-if="MeetingRoomId !== 0">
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
            meetingRooms: [],
            modalTitle: "",
            MeetingName: "",
            Capacity: "",
            MeetingRoomId: 0
        };
    },

    methods: {

        refreshData() {

            axios.get(variables.BOOKINGROOM_API_URL)
                .then(response => {
                    this.meetingRooms = response.data;
                })
                .catch(error => {
                    console.error("API Error:", error);
                });
        },

        addClick() {

            this.modalTitle = "Add Meeting Room";

            this.MeetingRoomId = 0;
            this.MeetingName = "";
            this.Capacity = "";

            const modal = new bootstrap.Modal(
                document.getElementById("exampleModal")
            );

            modal.show();
        },

        editClick(room) {

            this.modalTitle = "Edit Meeting Room";

            this.MeetingRoomId = room.id;
            this.MeetingName = room.name;
            this.Capacity = room.capacity;

            const modal = new bootstrap.Modal(
                document.getElementById("exampleModal")
            );

            modal.show();
        },

        createClick() {

            const room = {
                name: this.MeetingName,
                capacity: parseInt(this.Capacity)
            };

            axios.post(
                variables.BOOKINGROOM_API_URL,
                room
            )
            .then(response => {

                alert("Meeting Room Created Successfully");

                this.refreshData();

                bootstrap.Modal.getInstance(
                    document.getElementById("exampleModal")
                ).hide();
            })
            .catch(error => {

                console.error(error);
                alert("Failed to create meeting room");
            });
        },

        updateClick() {

    const room = {
        name: this.MeetingName,
        capacity: parseInt(this.Capacity)
    };

    console.log("Updating:", this.MeetingRoomId);
    console.log("Payload:", room);

    axios.put(
        `${variables.BOOKINGROOM_API_URL}/${this.MeetingRoomId}`,
        room
    )
    .then(() => {

        alert("Meeting Room Updated Successfully");

        this.refreshData();

        bootstrap.Modal
            .getInstance(document.getElementById("exampleModal"))
            .hide();
    })
    .catch(error => {

        console.error("Update Error:", error);

        if (error.response) {
            console.log("Status:", error.response.status);
            console.log("Response:", error.response.data);
        }

        alert("Failed to update meeting room");
    });
},

        deleteClick(id) {

            if (!confirm("Are you sure you want to delete this meeting room?")) {
                return;
            }

            axios.delete(
                `${variables.BOOKINGROOM_API_URL}/${id}`
            )
            .then(response => {

                alert("Meeting Room Deleted Successfully");

                this.refreshData();
            })
            .catch(error => {

                console.error(error);
                alert("Failed to delete meeting room");
            });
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

        console.log("MeetingRoom component mounted");

        this.refreshData();
    }
};