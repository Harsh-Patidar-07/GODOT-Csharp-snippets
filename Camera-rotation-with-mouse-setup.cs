    public override void _UnhandledInput(InputEvent @event)
    {
        // leave mouse on escape
        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            return;
        }

        // Re-capture cursor if you click back into the game
        if (@event is InputEventMouseButton && Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            return;
        }

        // Rotate Player (yaw) and Camera (pitch) only when mouse is captured
        if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            // Horizontal: rotate the whole Player around Y
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            // Vertical: rotate ONLY the Camera around X
            _camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);

            // Clamp vertical look so you can't flip upside down
            Vector3 camRot = _camera.Rotation;

            // make sure you make float variables : "cameraDownLock" and "cameraUpLock"
            camRot.X = Mathf.Clamp(camRot.X, Mathf.DegToRad(cameraDownLock), Mathf.DegToRad(cameraUpLock));
            
            _camera.Rotation = camRot;
        }
