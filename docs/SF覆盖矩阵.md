# SECS-II Stream / Function 覆盖矩阵

本矩阵与 [README.md](../README.md) 第 2.3 节声明的全部 Stream / Function 一一对应，由单元测试 `ProtocolCoverageTests.Readme_sf_table_is_fully_covered` 自动解析校验，确保文档、处理代码与自动化回环单测三者始终一致。

| SxFy | 方向 | 处理方法（文件:方法名） | 覆盖测试方法名 |
| --- | --- | --- | --- |
| `S1F1` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:AreYouThere` | `SessionTests.Active_receives_S1F2_and_a_handler_fault_does_not_stop_the_loop`, `ProtocolCoverageTests.S9F3_unknown_stream_and_S9F1_device_id_mismatch_reply_expected_errors` |
| `S1F1` | EQP → Host | `src/Secs.Gem/GemController.cs:AreYouThereAsync`, `src/Secs.Gem/GemController.cs:RequestOnlineAsync` | `Gem200Tests.Host_control_names_clock_and_are_you_there`, `E30StateModelTests.AttemptOnline_succeeds_via_s1f1_s1f2_and_gates_commands_while_attempting`, `E30StateModelTests.AttemptOnline_timeout_and_s1f0_abort_fall_back_to_configured_offline_state` |
| `S1F3` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:ReadStatus` | `VariableTests.Host_reads_and_writes_variables`, `ProtocolCoverageTests.S9F7_illegal_data_replies_with_mhead_while_valid_data_succeeds` |
| `S1F11` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:StatusNames` | `VariableTests.Host_reads_and_writes_variables` |
| `S1F13` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:Establish` | `CommunicationTests.Establish_control_modes_offline_reject_and_reconnect` |
| `S1F13` | EQP → Host | `src/Secs.Gem/GemController.cs:EstablishAsync` | `CommunicationTests.Establish_control_modes_offline_reject_and_reconnect`, `E30StateModelTests.CommunicationSubState_enters_WaitDelay_after_s1f13_failure_and_retries_after_delay` |
| `S1F15` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:RequestOffline` | `Gem200Tests.Host_control_names_clock_and_are_you_there`, `E30StateModelTests.S1F15_enters_HostOffline_and_S1F17_returns_online_while_EquipmentOffline_denies_S1F17` |
| `S1F17` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:RequestOnline` | `Gem200Tests.S1F17_before_establish_is_applied_when_communication_starts`, `E30StateModelTests.S1F15_enters_HostOffline_and_S1F17_returns_online_while_EquipmentOffline_denies_S1F17` |
| `S1F21` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:DataNames` | `Gem200Tests.Host_control_names_clock_and_are_you_there` |
| `S1F23` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:EventNames` | `Gem200Tests.Host_control_names_clock_and_are_you_there` |
| `S2F13` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:ReadStatus` | `VariableTests.Host_reads_and_writes_variables` |
| `S2F15` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:WriteConstants` | `VariableTests.Host_reads_and_writes_variables`, `ProtocolTests.Illegal_shapes_unknown_ids_offline_and_disconnect_keep_defined_replies` |
| `S2F17` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:DateTimeRequest` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip`, `ProtocolCoverageTests.S9F5_unknown_function_replies_with_mhead_while_known_function_succeeds` |
| `S2F21` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:LegacyRemoteCommand` | `ProtocolCoverageTests.S2F21_legacy_remote_command_enforces_gating_and_rejects_malformed` |
| `S2F23` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:TraceInitialize` | `Gem200Tests.Trace_sends_one_sample_and_stops` |
| `S2F25` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:LoopbackDiagnostic` | `ProtocolCoverageTests.S2F25_loopback_diagnostic_echoes_binary_and_rejects_malformed` |
| `S2F29` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:ConstantNames` | `Gem200Tests.Host_control_names_clock_and_are_you_there` |
| `S2F31` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:SetTime` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip`, `Gem200Tests.Host_control_names_clock_and_are_you_there` |
| `S2F33` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:DefineReports` | `CollectionEventTests.Event_report_disable_multiblock_and_unknown_vid`, `CollectionEventTests.Reloading_csv_keeps_the_host_report_link` |
| `S2F35` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:LinkReports` | `CollectionEventTests.Reloading_csv_keeps_the_host_report_link` |
| `S2F37` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:EnableEvents` | `CollectionEventTests.Event_report_disable_multiblock_and_unknown_vid`, `ProtocolCoverageTests.S6F13_annotated_event_report_succeeds_and_rejects_nonzero_ack_or_disabled` |
| `S2F39` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:MultiBlockInquire` | `ProtocolCoverageTests.S2F39_multi_block_inquire_grants_within_limit_and_rejects_oversize_or_offline` |
| `S2F41` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:RemoteCommand` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip`, `Gem200Tests.Local_and_offline_reject_remote_commands_with_state_and_remote_accepts`, `Gem200Tests.Remote_command_defaults_to_hcack_one_and_online_state_changes_mode` |
| `S2F43` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:SpoolConfigure` | `Gem200Tests.Spool_keeps_newest_out_and_replays_or_purges`, `Gem200Tests.FileSpoolStore_persists_across_restart_replays_in_order_and_truncates_by_capacity`, `ProtocolCoverageTests.S9F7_illegal_data_replies_with_mhead_while_valid_data_succeeds` |
| `S2F45` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:DefineLimits` | `Gem200Tests.Limits_reject_unknown_vid_and_report_a_transition` |
| `S2F47` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:ReadLimits` | `Gem200Tests.Limits_reject_unknown_vid_and_report_a_transition` |
| `S2F49` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:RemoteCommand` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip` |
| `S3F17` | Host → EQP | `src/Secs.Gem300/Gem300Host.cs:CarrierAction` | `CarrierJobTests.Slot_map_verification_reports_the_accepted_carrier`, `CarrierJobTests.Carrier_reply_timeout_returns_caack_2` |
| `S3F21` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:PortGroupDefinition` | `Gem300StateMachineTests.E87_load_port_transfer_access_and_stream3_services_s3f21_f23_f25_f27_work` |
| `S3F23` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:PortGroupAction` | `Gem300StateMachineTests.E87_load_port_transfer_access_and_stream3_services_s3f21_f23_f25_f27_work` |
| `S3F25` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:PortAction` | `Gem300StateMachineTests.E87_load_port_transfer_access_and_stream3_services_s3f21_f23_f25_f27_work` |
| `S3F27` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:ChangeAccess` | `Gem300StateMachineTests.E87_load_port_transfer_access_and_stream3_services_s3f21_f23_f25_f27_work` |
| `S5F1` | EQP → Host | `src/Secs.Gem/GemController.cs:PublishAlarmAsync` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip`, `Gem200Tests.Reports_terminal_cpack_alarm_ack_and_stream_nine` |
| `S5F3` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:EnableAlarm` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip`, `ProtocolTests.Illegal_shapes_unknown_ids_offline_and_disconnect_keep_defined_replies` |
| `S5F5` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:ListAlarms` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip` |
| `S5F7` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:ListAlarms` | `Gem200Tests.Reports_terminal_cpack_alarm_ack_and_stream_nine` |
| `S5F9` | EQP → Host | `src/Secs.Gem/GemController.cs:ExceptionPostAsync` | `ProtocolCoverageTests.S5F9_and_S5F13_exception_notify_and_recovery_request_round_trip`, `ExceptionE41Tests.E41_post_recover_abort_complete_clear_lifecycle_and_unknown_exid_rejection` |
| `S5F11` | EQP → Host | `src/Secs.Gem/GemController.cs:ExceptionClearAsync` | `ExceptionE41Tests.E41_post_recover_abort_complete_clear_lifecycle_and_unknown_exid_rejection`, `ExceptionE41Tests.E41_blocks_when_offline_and_persists_instance_across_reconnect` |
| `S5F13` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:ExceptionRecover` | `ProtocolCoverageTests.S5F9_and_S5F13_exception_notify_and_recovery_request_round_trip`, `ExceptionE41Tests.E41_post_recover_abort_complete_clear_lifecycle_and_unknown_exid_rejection` |
| `S5F15` | EQP → Host | `src/Secs.Gem/GemController.cs:ExceptionRecoverCompleteAsync` | `ExceptionE41Tests.E41_post_recover_abort_complete_clear_lifecycle_and_unknown_exid_rejection` |
| `S5F17` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:ExceptionRecoveryAbort` | `ExceptionE41Tests.E41_post_recover_abort_complete_clear_lifecycle_and_unknown_exid_rejection`, `ExceptionE41Tests.E41_blocks_when_offline_and_persists_instance_across_reconnect` |
| `S6F1` | EQP → Host | `src/Secs.Gem/Gem200Service.cs:RunTrace` | `Gem200Tests.Trace_sends_one_sample_and_stops` |
| `S6F3` | EQP → Host | `src/Secs.Gem/GemController.cs:SendDiscreteAsync` | `ProtocolCoverageTests.S6F3_discrete_data_and_outbound_S7F23_S7F25_formatted_recipe_round_trip` |
| `S6F5` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:MultiBlockInquireS6` | `StreamNineTests.S9F13_sent_on_conversation_timeout_and_releases_grant_for_subsequent_requests` |
| `S6F5` | EQP → Host | `src/Secs.Gem/GemController.cs:RequestGrantAsync` | `CollectionEventTests.Event_report_disable_multiblock_and_unknown_vid` |
| `S6F11` | EQP → Host | `src/Secs.Gem/GemController.cs:PostEventAsync` | `CollectionEventTests.Event_report_disable_multiblock_and_unknown_vid`, `Gem200Tests.End_to_end_demo_acceptance_loop_verifies_states_gating_events_and_reconnect`, `E30StateModelTests.Control_state_transitions_auto_publish_S6F11_when_ceids_configured` |
| `S6F13` | EQP → Host | `src/Secs.Gem/GemController.cs:EventPostAnnotated` | `ProtocolCoverageTests.S6F13_annotated_event_report_succeeds_and_rejects_nonzero_ack_or_disabled` |
| `S6F15` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:EventReportRequest` | `Gem200Tests.Reports_terminal_cpack_alarm_ack_and_stream_nine` |
| `S6F17` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:EventReportRequest` | `ProtocolCoverageTests.S6F17_annotated_event_report_request_replies_and_rejects_malformed_or_offline` |
| `S6F19` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:ReportRequest` | `ProtocolCoverageTests.S6F19_individual_report_request_replies_and_rejects_malformed_or_offline` |
| `S6F21` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:ReportRequest` | `ProtocolCoverageTests.S6F21_annotated_individual_report_request_replies_and_rejects_malformed_or_offline` |
| `S6F23` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:SpoolRequest` | `Gem200Tests.Spool_keeps_newest_out_and_replays_or_purges`, `Gem200Tests.FileSpoolStore_persists_across_restart_replays_in_order_and_truncates_by_capacity` |
| `S7F1` | Host → EQP | `src/Secs.Gem/RecipeService.cs:Inquire` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names` |
| `S7F1` | EQP → Host | `src/Secs.Gem/RecipeService.cs:TransferAsync` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names` |
| `S7F3` | Host → EQP | `src/Secs.Gem/RecipeService.cs:Receive` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names`, `SdkFeatureTests.Folder_recipes_travel_as_zip_and_replace_the_whole_folder` |
| `S7F3` | EQP → Host | `src/Secs.Gem/RecipeService.cs:TransferAsync` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names` |
| `S7F5` | Host → EQP | `src/Secs.Gem/RecipeService.cs:Send` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names`, `SdkFeatureTests.Custom_recipe_store_handles_every_recipe_message` |
| `S7F5` | EQP → Host | `src/Secs.Gem/RecipeService.cs:TransferAsync` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names` |
| `S7F17` | Host → EQP | `src/Secs.Gem/RecipeService.cs:Delete` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names`, `SdkFeatureTests.Recipes_with_extension_hide_the_extension_from_the_host` |
| `S7F19` | Host → EQP | `src/Secs.Gem/RecipeService.cs:Directory` | `RecipeTests.Unformatted_recipes_round_trip_and_reject_unsafe_names`, `SdkFeatureTests.Custom_recipe_store_handles_every_recipe_message` |
| `S7F23` | Host → EQP | `src/Secs.Gem/RecipeService.cs:ReceiveFormatted` | `FormatPpTests.Formatted_recipe_reads_defaults_and_rejects_bad_writes` |
| `S7F23` | EQP → Host | `src/Secs.Gem/RecipeService.cs:SendFormattedAsync` | `ProtocolCoverageTests.S6F3_discrete_data_and_outbound_S7F23_S7F25_formatted_recipe_round_trip` |
| `S7F25` | Host → EQP | `src/Secs.Gem/RecipeService.cs:SendFormatted` | `FormatPpTests.Formatted_recipe_reads_defaults_and_rejects_bad_writes` |
| `S7F25` | EQP → Host | `src/Secs.Gem/RecipeService.cs:RequestFormattedAsync` | `ProtocolCoverageTests.S6F3_discrete_data_and_outbound_S7F23_S7F25_formatted_recipe_round_trip` |
| `S7F27` | EQP → Host | `src/Secs.Gem/RecipeService.cs:SendVerificationAsync` | `ProtocolCoverageTests.S7F27_recipe_verification_outbound_reports_ok_and_errors_and_rejects_offline` |
| `S9F1` | EQP → Host | `src/Secs.Hsms/HsmsEngine.cs:HandleDataFrame`（自研引擎全主消息校验）；`Secs4Net 3.1.0`（可选引擎除 F1 外校验） | `ProtocolCoverageTests.S9F3_unknown_stream_and_S9F1_device_id_mismatch_reply_expected_errors`, `SecsHsmsTests.HsmsEngine_sends_S9F1_on_device_id_mismatch_and_fails_pending_on_S9Fx` |
| `S9F3` | EQP → Host | `src/Secs.Gem/GemController.cs:DispatchAsync` / `ReplyStreamNineAsync` | `ProtocolCoverageTests.S9F3_unknown_stream_and_S9F1_device_id_mismatch_reply_expected_errors` |
| `S9F5` | EQP → Host | `src/Secs.Gem/GemController.cs:DispatchAsync` / `ReplyStreamNineAsync` | `ProtocolCoverageTests.S9F5_unknown_function_replies_with_mhead_while_known_function_succeeds` |
| `S9F7` | EQP → Host | `src/Secs.Gem/GemController.cs:ReplyStreamNineAsync` | `ProtocolCoverageTests.S9F7_illegal_data_replies_with_mhead_while_valid_data_succeeds`, `ProtocolTests.Illegal_shapes_unknown_ids_offline_and_disconnect_keep_defined_replies` |
| `S9F9` | EQP → Host | `src/Secs.Gem/SecsSession.cs:SendAsync` / `TrySendS9F9Async` | `StreamNineTests.S9F9_sent_on_t3_timeout_with_matching_shead_and_suppressed_when_disabled` |
| `S9F11` | EQP → Host | `src/Secs.Gem/GemController.cs:DispatchAsync` / `ReplyStreamNineAsync` | `ProtocolCoverageTests.S9F11_data_too_long_replies_with_mhead_while_within_limit_succeeds`, `Gem200Tests.Reports_terminal_cpack_alarm_ack_and_stream_nine` |
| `S9F13` | EQP → Host | `src/Secs.Gem/GemController.cs:WatchConversationTimeoutAsync` | `StreamNineTests.S9F13_sent_on_conversation_timeout_and_releases_grant_for_subsequent_requests` |
| `S10F1` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:HostTerminal` | `Gem200Tests.Host_s10f1_with_two_ascii_items_replies_s10f2` |
| `S10F1` | EQP → Host | `src/Secs.Gem/GemController.cs:TerminalRequestAsync` | `Gem200Tests.Reports_terminal_cpack_alarm_ack_and_stream_nine` |
| `S10F3` | Host → EQP | `src/Secs.Gem/GemProtocol.cs:Terminal` | `AlarmCommandTests.Alarms_remote_terminal_and_clock_round_trip`, `ProtocolTests.Illegal_shapes_unknown_ids_offline_and_disconnect_keep_defined_replies` |
| `S10F5` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:TerminalLines` | `Gem200Tests.Reports_terminal_cpack_alarm_ack_and_stream_nine` |
| `S10F9` | Host → EQP | `src/Secs.Gem/Gem200Service.cs:BroadcastTerminal` | `ProtocolCoverageTests.S10F9_broadcast_terminal_delivers_message_and_rejects_offline_or_malformed` |
| `S14F1` | Host → EQP | `src/Secs.Gem300/Gem300Host.cs:GetAttributes` | `CarrierJobTests.GetAttr_reads_an_accepted_carrier_and_unknown_objects_stay_quiet`, `Gem300StateMachineTests.E87_carrier_id_slotmap_accessing_state_machines_enforce_transitions_and_emit_ceids`, `Gem300StateMachineTests.E87_load_port_transfer_access_and_stream3_services_s3f21_f23_f25_f27_work`, `Gem300StateMachineTests.E90_substrate_tracking_and_e39_s14f3_f5_f7_f11_full_lifecycle_work` |
| `S14F3` | Host → EQP | `src/Secs.Gem300/Gem300SubstrateAndE39.cs:SetAttributes` | `Gem300StateMachineTests.E90_substrate_tracking_and_e39_s14f3_f5_f7_f11_full_lifecycle_work` |
| `S14F5` | Host → EQP | `src/Secs.Gem300/Gem300SubstrateAndE39.cs:GetObjectTypes` | `Gem300StateMachineTests.E90_substrate_tracking_and_e39_s14f3_f5_f7_f11_full_lifecycle_work` |
| `S14F7` | Host → EQP | `src/Secs.Gem300/Gem300SubstrateAndE39.cs:GetAttributeNames` | `Gem300StateMachineTests.E90_substrate_tracking_and_e39_s14f3_f5_f7_f11_full_lifecycle_work` |
| `S14F9` | Host → EQP | `src/Secs.Gem300/Gem300Host.cs:CreateObject` | `CarrierJobTests.Process_and_control_jobs_require_accepted_carrier_and_job`, `CarrierJobTests.Accepted_control_job_moves_occupied_slots_to_the_process_module_and_back` |
| `S14F11` | Host → EQP | `src/Secs.Gem300/Gem300SubstrateAndE39.cs:DeleteObject` | `Gem300StateMachineTests.E90_substrate_tracking_and_e39_s14f3_f5_f7_f11_full_lifecycle_work` |
| `S14F27` | Host → EQP | `src/Secs.Gem300/Gem300Host.cs:ServiceNames` | `CarrierJobTests.GetAttr_reads_an_accepted_carrier_and_unknown_objects_stay_quiet` |
| `S16F5` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:ProcessJobCommand` | `Gem300StateMachineTests.E40_process_job_commands_s16f5_s16f17_s16f19_enforce_state_machine` |
| `S16F11` | Host → EQP | `src/Secs.Gem300/Gem300Host.cs:ProcessJobs` | `CarrierJobTests.Process_and_control_jobs_require_accepted_carrier_and_job`, `CarrierJobTests.Carrier_reply_stays_with_the_request_that_is_waiting` |
| `S16F15` | Host → EQP | `src/Secs.Gem300/Gem300Host.cs:ProcessJobs` | `CarrierJobTests.S16F15_multi_process_job_create_accepts_and_rejects_denied_malformed_and_offline`, `Gem300StateMachineTests.E40_s16f21_pr_get_space_tracks_active_queue_capacity` |
| `S16F17` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:ProcessJobDequeue` | `Gem300StateMachineTests.E40_process_job_commands_s16f5_s16f17_s16f19_enforce_state_machine`, `Gem300StateMachineTests.E40_s16f21_pr_get_space_tracks_active_queue_capacity` |
| `S16F19` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:ProcessJobGetAll` | `Gem300StateMachineTests.E40_process_job_commands_s16f5_s16f17_s16f19_enforce_state_machine` |
| `S16F21` | Host → EQP | `src/Secs.Gem300/Gem300SubstrateAndE39.cs:ProcessJobGetSpace` | `Gem300StateMachineTests.E40_s16f21_pr_get_space_tracks_active_queue_capacity` |
| `S16F27` | Host → EQP | `src/Secs.Gem300/Gem300StateMachines.cs:ControlJobCommand` | `Gem300StateMachineTests.E94_control_job_s16f27_supports_pause_resume_stop_cancel_deselect_hoq_and_rejects_illegal`, `Gem300StateMachineTests.E94_cj_abort_cancels_running_job_and_marks_carrier_stopped` |
